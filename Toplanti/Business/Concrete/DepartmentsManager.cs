using Business.Abstract;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class DepartmentsManager : IDepartmentsService
    {
        private ITYDbDal _tyDal;
        public DepartmentsManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
        }

        public DepartmentMeetingTypeRel DepartmentMeetingTypeRel(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentId", id);
            return _tyDal.Get<DepartmentMeetingTypeRel>("SELECT * FROM DepartmentMeetingTypeRel WHERE DepartmentId=@DepartmentId", parameters);
        }

        public DepartmentMeetingTypeRel DepartmentMeetingTypeRelByDMTRelID(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DMTRelID", id);
            return _tyDal.Get<DepartmentMeetingTypeRel>(@"SELECT D.DMTRelID,d.DepartmentId,D.MeetingTypeId,D.Status,M.MeetingTypeName FROM DepartmentMeetingTypeRel AS D
              LEFT OUTER JOIN MeetingTypes AS M ON D.MeetingTypeId = M.MeetingTypeID WHERE DMTRelID =@DMTRelID", parameters);
        }

        public List<Departments> GetAllDepartments()
        {
            return _tyDal.GetList<Departments>("SELECT * FROM Departments");
        }

        public List<DepartmentMeetingTypeRel> GetDepartmentMeetingTypeRel(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentId", id);
            return _tyDal.GetList<DepartmentMeetingTypeRel>(@"SELECT D.*, M.MeetingTypeName,DE.DepartmentName FROM DepartmentMeetingTypeRel AS D LEFT OUTER JOIN Departments AS DE ON DE.DepartmentID=D.DepartmentId
              LEFT OUTER JOIN MeetingTypes AS M ON D.MeetingTypeId = M.MeetingTypeID WHERE D.DepartmentId=@DepartmentId", parameters);
        }

        public Departments GetDepartments(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentID", id);
            return id == 0 ? new Departments { DepartmentID = 0, Status = true } :  _tyDal.Get<Departments>("SELECT * FROM Departments WHERE DepartmentID=@DepartmentID", parameters);
        }

        public bool InsertDepartments(Departments departments)
        {
            return _tyDal.Add("INSERT INTO Departments (DepartmentName) VALUES (@DepartmentName)", departments) >= 0;
        }

        public List<Departments> PagingAllDepartmentsInfo(string searchText, int pageIndex, int pageSize)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@pageIndex", pageIndex);
            parameters.Add("@pageSize", pageSize);
            return _tyDal.GetAllProcedure<Departments>("GetAllDepartmentsInfoPaging", parameters);
        }

        public bool UpdateDepartments(Departments departments)
        {
            return _tyDal.Update("UPDATE Departments SET DepartmentName=@DepartmentName, Status=@Status WHERE DepartmentID=@DepartmentID", departments) >= 0;
        }
    }
}
