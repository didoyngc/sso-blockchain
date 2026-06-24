'use strict';

const { WorkloadModuleBase } = require('@hyperledger/caliper-core');
const { generateSecret, generateSync } = require('otplib');

class TOTPVerifyWorkload extends WorkloadModuleBase {
    constructor() {
        super();
        this.txIndex = -1;
        this.users = []; // Array to hold the pool of users
        this.poolSize = 100; // Number of users to pre-register; can be overridden per round
    }

    async initializeWorkloadModule(workerIndex, totalWorkers, roundIndex, roundArguments, sutAdapter, sutContext) {
        await super.initializeWorkloadModule(workerIndex, totalWorkers, roundIndex, roundArguments, sutAdapter, sutContext);
        this.poolSize = roundArguments.poolSize || this.poolSize;
        
        console.log(`Worker ${workerIndex}: Initializing workload with a pool of ${this.poolSize} users...`);
        
        for (let i = 0; i < this.poolSize; i++) {
            const email = `user_${workerIndex}_${i}_${Date.now()}@test.com`;
            const secret = generateSecret();
            
            const registerRequest = {
                contractId: 'sso_smartcontract',
                contractFunction: 'SSOSmartContract:RegisterUser',
                contractArguments: [email],
                transientMap: {
                    totp_secret: secret
                },
                readOnly: false
            };

            await this.sutAdapter.sendRequests(registerRequest);
            this.users.push({ email, secret });
        }
        
        console.log(`Worker ${workerIndex}: Registration complete for ${this.poolSize} users.`);
    }

    async submitTransaction() {
        this.txIndex++;
        
        // Use each user at most once per round when poolSize is configured above the
        // per-worker tx count. This avoids measuring intentional same-window replay.
        const userIndex = this.txIndex % this.users.length;
        const user = this.users[userIndex];
        
        // Generate current TOTP code using the registered secret
        let code = "000000";
        try {
             code = generateSync({ secret: user.secret });
        } catch (e) {
             // Ignore generate error if secret is invalid, let it fail on chain
        }

        const verifyRequest = {
            contractId: 'sso_smartcontract',
            contractFunction: 'SSOSmartContract:VerifyTOTPCode',
            contractArguments: [user.email],
            transientMap: {
                totp_code: code
            },
            readOnly: false // Verify is a transaction that writes to the ledger
        };

        return this.sutAdapter.sendRequests(verifyRequest);
    }
}

function createWorkloadModule() {
    return new TOTPVerifyWorkload();
}

module.exports.createWorkloadModule = createWorkloadModule;
