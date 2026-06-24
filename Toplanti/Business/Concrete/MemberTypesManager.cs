using Business.Abstract;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class MemberTypesManager: IMemberTypesService
    {
        private ITYDbDal _tyDal;
        public MemberTypesManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
        }

        public List<MemberTypes> GetAllMemberTypes()
        {
            return _tyDal.GetList<MemberTypes>("SELECT * FROM MemberTypes WHERE Status=1 AND MemberTypeName NOT IN('Sistem Yöneticisi','Toplantı Yöneticisi')");
        }

        public int GetMemberTypeId(string memberType)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MemberTypeName", memberType);
            return _tyDal.Get<MemberTypes>("SELECT * FROM MemberTypes WHERE MemberTypeName=@MemberTypeName", parameters).MemberTypeID;
        }

        public MemberTypes GetMemberTypes(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MemberTypeID", id);
            return id==0 ? new MemberTypes { MemberTypeID=0, Status=true } : _tyDal.Get<MemberTypes>("SELECT * FROM MemberTypes WHERE MemberTypeID=@MemberTypeID", parameters);
        }

        public bool InsertMemberTypes(MemberTypes memberTypes)
        {
            return _tyDal.Add("INSERT INTO MemberTypes (MemberTypeName, Status) VALUES (@MemberTypeName,@Status)", memberTypes) >= 0;
        }

        public List<MemberTypes> PagingAllMemberTypesInfo(string searchText, int pageIndex, int pageSize)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@pageIndex", pageIndex);
            parameters.Add("@pageSize", pageSize);
            return _tyDal.GetAllProcedure<MemberTypes>("GetAllMemberTypesInfoPaging", parameters);
        }

        public bool UpdateMemberTypes(MemberTypes memberTypes)
        {
            return _tyDal.Update("UPDATE MemberTypes SET MemberTypeName=@MemberTypeName, Status=@Status WHERE MemberTypeID=@MemberTypeID", memberTypes) >= 0;
        }
    }
}
