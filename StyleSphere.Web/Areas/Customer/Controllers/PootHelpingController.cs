using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StyleSphere.Models;
using System;
using System.Collections.Generic;

namespace StyleSphere.Web.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class PootHelpingController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new UserInfoViewModel());
        }

        [HttpPost]
        public IActionResult Index(UserInfoViewModel model)
        {
            try
            {
                var tips = GenerateTips(model);
                model.Tips = tips;
                return View(model);
            }
            catch (Exception ex)
            {
                var tips = new List<string> { ex.Message };
                model.Tips = tips;
                return View(model);
            }
        }

        private List<string> GenerateTips(UserInfoViewModel model)
        {
            var tips = new List<string>();

            // Example logic to determine clothing sizes
            if (model.Gender == "Male")
            {
                if (model.Height < 160)
                {
                    tips.Add("الحجم المقترح: صغير (S)");
                }
                else if (model.Height >= 160 && model.Height < 180)
                {
                    tips.Add("الحجم المقترح: متوسط (M)");
                }
                else
                {
                    tips.Add("الحجم المقترح: كبير (L) أو أكبر (XL)");
                }

                if (model.Weight > 90)
                {
                    tips.Add("نوصي بتجربة الملابس الكبيرة (XL) أو أكبر (XXL)");
                }
            }
            else if (model.Gender == "Female")
            {
                if (model.Height < 150)
                {
                    tips.Add("الحجم المقترح: صغير (S) أو أصغر");
                }
                else if (model.Height >= 150 && model.Height < 170)
                {
                    tips.Add("الحجم المقترح: متوسط (M)");
                }
                else
                {
                    tips.Add("الحجم المقترح: كبير (L)");
                }

                if (model.Weight > 70)
                {
                    tips.Add("نوصي بتجربة الملابس الكبيرة (L) أو أكبر");
                }
            }

            return tips;
        }
    }
}
