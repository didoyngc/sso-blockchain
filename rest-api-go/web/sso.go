package web

import (
	"encoding/json"
	"fmt"
	"net/http"
	"strings"

	"github.com/hyperledger/fabric-gateway/pkg/client"
)

const (
	ssoChaincodeID = "sso_smartcontract"
	ssoChannelID   = "mychannel"
)

type registerUserRequest struct {
	Email      string `json:"email"`
	TOTPSecret string `json:"totpSecret"`
}

type verifyTOTPRequest struct {
	Email    string `json:"email"`
	TOTPCode string `json:"totpCode"`
}

type revokeUserRequest struct {
	Email string `json:"email"`
}

type apiResponse struct {
	Success       bool   `json:"success"`
	TransactionID string `json:"transactionId,omitempty"`
	Response      string `json:"response,omitempty"`
	Error         string `json:"error,omitempty"`
}

func decodeJSON(r *http.Request, target interface{}) error {
	decoder := json.NewDecoder(r.Body)
	decoder.DisallowUnknownFields()
	return decoder.Decode(target)
}

func writeJSON(w http.ResponseWriter, status int, payload interface{}) {
	w.Header().Set("Content-Type", "application/json")
	w.WriteHeader(status)
	_ = json.NewEncoder(w).Encode(payload)
}

func validateRequired(value string, field string) error {
	if strings.TrimSpace(value) == "" {
		return fmt.Errorf("%s is required", field)
	}
	return nil
}

func (setup *OrgSetup) ssoContract() *client.Contract {
	network := setup.Gateway.GetNetwork(ssoChannelID)
	return network.GetContract(ssoChaincodeID)
}

func (setup *OrgSetup) RegisterSSOUser(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost {
		writeJSON(w, http.StatusMethodNotAllowed, apiResponse{Success: false, Error: "method not allowed"})
		return
	}

	var request registerUserRequest
	if err := decodeJSON(r, &request); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}
	if err := validateRequired(request.Email, "email"); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}
	if err := validateRequired(request.TOTPSecret, "totpSecret"); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}

	result, err := setup.ssoContract().Submit(
		"SSOSmartContract:RegisterUser",
		client.WithArguments(request.Email),
		client.WithTransient(map[string][]byte{"totp_secret": []byte(request.TOTPSecret)}),
	)
	if err != nil {
		writeJSON(w, http.StatusBadGateway, apiResponse{Success: false, Error: err.Error()})
		return
	}

	writeJSON(w, http.StatusOK, apiResponse{Success: true, Response: string(result)})
}

func (setup *OrgSetup) VerifySSOTOTP(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost {
		writeJSON(w, http.StatusMethodNotAllowed, apiResponse{Success: false, Error: "method not allowed"})
		return
	}

	var request verifyTOTPRequest
	if err := decodeJSON(r, &request); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}
	if err := validateRequired(request.Email, "email"); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}
	if err := validateRequired(request.TOTPCode, "totpCode"); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}

	result, err := setup.ssoContract().Submit(
		"SSOSmartContract:VerifyTOTPCode",
		client.WithArguments(request.Email),
		client.WithTransient(map[string][]byte{"totp_code": []byte(request.TOTPCode)}),
	)
	if err != nil {
		writeJSON(w, http.StatusUnauthorized, apiResponse{Success: false, Error: err.Error()})
		return
	}

	writeJSON(w, http.StatusOK, apiResponse{
		Success:  strings.TrimSpace(string(result)) == "true",
		Response: string(result),
	})
}

func (setup *OrgSetup) RevokeSSOUser(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost {
		writeJSON(w, http.StatusMethodNotAllowed, apiResponse{Success: false, Error: "method not allowed"})
		return
	}

	var request revokeUserRequest
	if err := decodeJSON(r, &request); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}
	if err := validateRequired(request.Email, "email"); err != nil {
		writeJSON(w, http.StatusBadRequest, apiResponse{Success: false, Error: err.Error()})
		return
	}

	result, err := setup.ssoContract().Submit("SSOSmartContract:RevokeUser", client.WithArguments(request.Email))
	if err != nil {
		writeJSON(w, http.StatusBadGateway, apiResponse{Success: false, Error: err.Error()})
		return
	}

	writeJSON(w, http.StatusOK, apiResponse{Success: true, Response: string(result)})
}

func (setup OrgSetup) GetSSOUsers(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodGet {
		writeJSON(w, http.StatusMethodNotAllowed, apiResponse{Success: false, Error: "method not allowed"})
		return
	}

	result, err := setup.ssoContract().EvaluateTransaction("SSOSmartContract:GetAllUsers")
	if err != nil {
		writeJSON(w, http.StatusBadGateway, apiResponse{Success: false, Error: err.Error()})
		return
	}

	w.Header().Set("Content-Type", "application/json")
	_, _ = w.Write(result)
}
