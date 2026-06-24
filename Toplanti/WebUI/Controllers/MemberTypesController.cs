using Business.Abstract;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    public class MemberTypesController : Controller
    {
        private IMemberTypesService _memberTypesService;
        public MemberTypesController(IMemberTypesService memberTypesService)
        {
            _memberTypesService = memberTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult PagingAllMemberTypesInfo(string searchText, int pageIndex, int pageSize)
        {
            List<MemberTypes> model = new List<MemberTypes>();
            model = _memberTypesService.PagingAllMemberTypesInfo(searchText == null ? "" : searchText, pageIndex, pageSize);
            if (model != null) { return Json(new SuccessDataResult<List<MemberTypes>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public ActionResult MemberTypesInfoUpdate(int id)
        {
            return PartialView(_memberTypesService.GetMemberTypes(id));
        }
        [HttpPost]
        public ActionResult MemberTypesInfoUpdatePost(MemberTypes memberTypes)
        {
            if (memberTypes.MemberTypeID > 0)
            {
                _memberTypesService.UpdateMemberTypes(memberTypes);
                return RedirectToAction("Index", "MemberTypes");
            }
            _memberTypesService.InsertMemberTypes(memberTypes);
            return RedirectToAction("Index", "MemberTypes");
        }
    }
}
