using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IDepartmentsService
    {
        Departments GetDepartments(int id);
        List<Departments> PagingAllDepartmentsInfo(string searchText, int pageIndex, int pageSize);
        bool UpdateDepartments(Departments department);
        bool InsertDepartments(Departments department);
        List<DepartmentMeetingTypeRel> GetDepartmentMeetingTypeRel(int id);
        DepartmentMeetingTypeRel DepartmentMeetingTypeRel(int id);
        DepartmentMeetingTypeRel DepartmentMeetingTypeRelByDMTRelID(int id);
        List<Departments> GetAllDepartments();
    }
}