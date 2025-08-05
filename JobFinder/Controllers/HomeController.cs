using JobFinder.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JobFinder.Controllers
{
    public class HomeController : Controller
    {

        private readonly JobFinderContext _context;
        private readonly IWebHostEnvironment _env;
        public HomeController(JobFinderContext jobFinderContext, IWebHostEnvironment webHostEnvironment)
        {
            _context = jobFinderContext;
            _env = webHostEnvironment;
        }


        public IActionResult Index()
        {
            ViewBag.Customers = _context.Customer.Count();
            ViewBag.Company = _context.Company.Count();
            ViewBag.Jobs = _context.EmploymentAd.Count();

            //Get User Feed About Web site
            var usersFeed = _context.Feeds.DefaultIfEmpty().ToList();
            var usersInfo = _context.Customer.DefaultIfEmpty().ToList();
            var innerJoin = from customer in usersInfo
                            join testimanal in usersFeed
                            on customer.CustomerId equals testimanal.CustomerId

                            select new UserFeeds
                            {
                                customers = customer,
                                review = testimanal,

                            };

            //Get Jobs From Web Site
            var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(rec => rec.IsActive == true).ToList();
            var company = _context.Company.DefaultIfEmpty().ToList();
            var level = _context.Level.DefaultIfEmpty().ToList();
            var pay = _context.PayRange.DefaultIfEmpty().ToList();
            var type = _context.JobType.DefaultIfEmpty().ToList();
            var title = _context.JobTitle.DefaultIfEmpty().ToList();

            var innerJoinForJobs = from com in company
                                   join ads in jobs on com.CompanyId equals ads.CompanyId
                                   join l in level on ads.LevelId equals l.LevelId
                                   join p in pay on ads.PayRangeId equals p.PayRangeId
                                   join ty in type on ads.JobTypeId equals ty.JopTypeId
                                   join t in title on ads.JobTitleId equals t.JobTitleId

                                   select new CompanyJobs
                                   {
                                       company = com,
                                       JobAds = ads,
                                       level = l,
                                       type = ty,
                                       titles = t,
                                       payments = p

                                   };
            List<JobType> fundList = _context.JobType.ToList();
            ViewBag.Funds = fundList;

            return View(Tuple.Create(innerJoinForJobs, innerJoin));

        }

        public IActionResult AboutUs()
        {
            return View();
        }


        public IActionResult Contactus()
        {
            return View();
        }



        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(String usermail, String password)
        {
            var auth = _context.Login
                 .Where(x => x.Email.Equals(usermail) && x.Password == password).FirstOrDefault();
            if (auth != null)
            {
                switch (auth.RoleTypeId)
                {
                    case 1:
                        HttpContext.Session.SetInt32("Id", (int)auth.CustomerId);
                        return RedirectToAction("Index", "User");
                    case 2:
                       
                        HttpContext.Session.SetInt32("Id", (int)auth.CustomerId);
                        return RedirectToAction("Index", "Company");
                    
                }
            }

            return View();
        }


        public IActionResult Register()
        {
            var status = _context.Status.DefaultIfEmpty().ToList();
            return View(status);
        }

        [HttpPost]
        public async Task<IActionResult> Register(String fullName,String phone,String address,DateTime dob,
            IFormFile Image,IFormFile Cv,String pio,String jTitle,int statusId,String mail,String pass)
        {
            if (Image != null && Cv !=null)
            {
                String wRootPath = _env.WebRootPath;
                String cvfileName = Guid.NewGuid().ToString() + "_" + Cv.FileName;
                String fileName = Guid.NewGuid().ToString() + "_" +Image.FileName;
                var path1 = Path.Combine(wRootPath + "/Uploads", fileName);
                var path2 = Path.Combine(wRootPath + "/Uploads", cvfileName);
                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await Image.CopyToAsync(filestream);
                }
                using (var filestream = new FileStream(path2, FileMode.Create))
                {
                    await Cv.CopyToAsync(filestream);
                }

                Customer jobSeekers = new Customer();
                jobSeekers.Name = fullName;
                jobSeekers.PhoneNumber = phone;
                jobSeekers.Address = address;
                jobSeekers.BirthDate = dob;
                jobSeekers.ProfileImagePath = fileName;
                jobSeekers.CvFilePath = cvfileName;
                jobSeekers.StatusId = statusId;
                jobSeekers.Pio = pio;
                jobSeekers.JobTitle = jTitle;
                jobSeekers.CreateationDate = DateTime.Now;
                jobSeekers.LastUpdate=DateTime.Now;


                _context.Customer.Add(jobSeekers);
                await _context.SaveChangesAsync();

                //Saving Login Information
                Login userCredintails = new Login();
                userCredintails.Email =mail;
                userCredintails.Password = pass;
                userCredintails.RoleTypeId = 1;
                userCredintails.CreationDate= DateTime.Now;
                userCredintails.LastUpdate= DateTime.Now;
                userCredintails.CustomerId = _context.Customer.OrderByDescending(x => x.CustomerId)
                    .FirstOrDefault().CustomerId;
                _context.Login.Add(userCredintails);
                /*users.ImagePath = fileName; */
                await _context.SaveChangesAsync();
                return RedirectToAction("Login", "Home");
            }
            return View();
        }





        public IActionResult ResetPass()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ResetPass(String email, String newPassword, String confirmPassword)
        {
            var auth = _context.Login.Where(y => y.Email.Equals(email)).FirstOrDefault();
            if (auth != null)
            {
                if (newPassword.Equals(confirmPassword))
                {
                    auth.Password = newPassword;
                    _context.Update(auth);
                    _context.SaveChanges();
                    return RedirectToAction("Login", "Home");
                }
            }
            return View();
        }

        public IActionResult Jobs()
        {
            // Make Filltering Option Raedy
            List<JobType> jobTypes = _context.JobType.ToList();
            ViewBag.JobsType = jobTypes;
            
            List<Level> joblevels = _context.Level.ToList();
            ViewBag.JobsLevel = joblevels;


            List<Category> jobcategory = _context.Category.ToList();
            ViewBag.JobsCategory = jobcategory;

            List<PayRange> jobpay = _context.PayRange.Where(x=> x.Minumum >= 200).ToList();
            ViewBag.JobsPays = jobpay;

            //************************************************************
            //Get Jobs From Web Site
            var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
            var company = _context.Company.DefaultIfEmpty().ToList();
            var level = _context.Level.DefaultIfEmpty().ToList();
            var pay = _context.PayRange.DefaultIfEmpty().ToList();
            var type = _context.JobType.DefaultIfEmpty().ToList();
            var title = _context.JobTitle.DefaultIfEmpty().ToList();

            var innerJoinForJobs = from com in company
                                   join ads in jobs on com.CompanyId equals ads.CompanyId
                                   join l in level on ads.LevelId equals l.LevelId
                                   join p in pay on ads.PayRangeId equals p.PayRangeId
                                   join ty in type on ads.JobTypeId equals ty.JopTypeId
                                   join t in title on ads.JobTitleId equals t.JobTitleId

                                   select new CompanyJobs
                                   {
                                       company = com,
                                       JobAds = ads,
                                       level = l,
                                       type = ty,
                                       titles = t,
                                       payments = p

                                   };
            return View(innerJoinForJobs);
        }


        [HttpPost]
        public IActionResult FillteringJob(int? typesId,int? levelId,int? payId)
        {
            if(typesId == null && levelId == null && payId == null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive==true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs",innerJoinForJobs);
            }
            else if(typesId == null && levelId == null && payId != null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                 var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(e=>e.PayRangeId==payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId == null && levelId != null && payId == null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().Where(e=>e.LevelId==levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId != null && levelId == null && payId == null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(e=>e.JopTypeId==typesId).ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId == null && levelId != null && payId != null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().Where(x=>x.LevelId==levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(x=>x.PayRangeId==payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId != null && levelId == null && payId != null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(x=>x.PayRangeId==payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x=>x.JopTypeId==typesId).ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId != null && levelId != null && payId == null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().Where(x=>x.LevelId==levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x=>x.JopTypeId==typesId).ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else if (typesId != null && levelId != null && payId != null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().Where(x=>x.LevelId==levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(x=>x.PayRangeId==payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x=>x.JopTypeId==typesId).ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public IActionResult FillteringServices(int? id)
        {
            int? typesId = id;
            if (typesId == null)
            {
                // Make Filltering Option Raedy
                List<ServiceType> serviceTypes = _context.ServiceType.ToList();
                ViewBag.ServiceType = serviceTypes;


                //Get Jobs From Web Site
                var service = _context.Service.DefaultIfEmpty().ToList();
                var types = _context.ServiceType.DefaultIfEmpty().ToList();
                var pays = _context.PayRange.DefaultIfEmpty().ToList();
                var customer = _context.Customer.DefaultIfEmpty().ToList();
                var logins = _context.Login.DefaultIfEmpty().ToList();

                var innerJoinForService = from ser in service
                                          join ty in types on ser.ServiceTypeId equals ty.ServiceTypeId
                                          join p in pays on ser.PayRangeId equals p.PayRangeId
                                          join c in customer on ser.CustomerId equals c.CustomerId
                                          join l in logins on c.CustomerId equals l.CustomerId

                                          select new AvailableService
                                          {
                                              customer = c,
                                              service = ser,

                                              type = ty,

                                              payments = p,
                                              logins = l

                                          };
                return View("Services", innerJoinForService);
            }
            else
            {
                // Make Filltering Option Raedy
                List<ServiceType> serviceTypes = _context.ServiceType.ToList();
                ViewBag.ServiceType = serviceTypes;


                //Get Jobs From Web Site
                var service = _context.Service.DefaultIfEmpty().Where(rec => rec.ServiceTypeId == typesId).ToList();
                var types = _context.ServiceType.DefaultIfEmpty().ToList();
                var pays = _context.PayRange.DefaultIfEmpty().ToList();
                var customer = _context.Customer.DefaultIfEmpty().ToList();
                var logins = _context.Login.DefaultIfEmpty().ToList();

                var innerJoinForService = from ser in service
                                          join ty in types on ser.ServiceTypeId equals ty.ServiceTypeId
                                          join p in pays on ser.PayRangeId equals p.PayRangeId
                                          join c in customer on ser.CustomerId equals c.CustomerId
                                          join l in logins on c.CustomerId equals l.CustomerId

                                          select new AvailableService
                                          {
                                              customer = c,
                                              service = ser,

                                              type = ty,

                                              payments = p,
                                              logins = l

                                          };
                return View("Services", innerJoinForService);
            }


        }

        [HttpPost]
        public IActionResult SearchForJobByTextAndType(int? typeId,String queryText)
        {
            if (typeId == null)
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
            else
            {
                // Make Filltering Option Raedy
                List<JobType> jobTypes = _context.JobType.ToList();
                ViewBag.JobsType = jobTypes;

                List<Level> joblevels = _context.Level.ToList();
                ViewBag.JobsLevel = joblevels;


                List<Category> jobcategory = _context.Category.ToList();
                ViewBag.JobsCategory = jobcategory;

                List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
                ViewBag.JobsPays = jobpay;

                //************************************************************
                //Get Jobs From Web Site
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
                var company = _context.Company.DefaultIfEmpty().ToList();
                var level = _context.Level.DefaultIfEmpty().ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(t => t.JopTypeId == (int)typeId).ToList();
                var title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();

                var innerJoinForJobs = from com in company
                                       join ads in jobs on com.CompanyId equals ads.CompanyId
                                       join l in level on ads.LevelId equals l.LevelId
                                       join p in pay on ads.PayRangeId equals p.PayRangeId
                                       join ty in type on ads.JobTypeId equals ty.JopTypeId
                                       join t in title on ads.JobTitleId equals t.JobTitleId

                                       select new CompanyJobs
                                       {
                                           company = com,
                                           JobAds = ads,
                                           level = l,
                                           type = ty,
                                           titles = t,
                                           payments = p

                                       };
                return View("Jobs", innerJoinForJobs);
            }
        }

        [HttpPost]
        public IActionResult SearchByNameAndPublishDate(String queryText,int? dateQuery)
        {
            var title= _context.JobTitle.DefaultIfEmpty().ToList();
            var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x => x.IsActive == true).ToList();
            //Just Text
            //.Where(x => GetIso8601WeekOfYear(x.Date) == GetIso8601WeekOfYear(DateTime.Now));
            if (dateQuery==null)
            {
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //Text and Today
            else if (dateQuery==1)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e=>e.CreationDate.Date==DateTime.Now.Date).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //YestarDay
            else if (dateQuery==2)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.CreationDate >= DateTime.Now.AddDays(-1)).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //With In Week
            else if (dateQuery==3)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.CreationDate >= DateTime.Now.AddDays(-7)).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //With In Month
            else if (dateQuery == 4)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.CreationDate.AddMonths(0) <= DateTime.Now.AddMonths(-1)).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            else
            {
                 title = _context.JobTitle.DefaultIfEmpty().ToList();
            }


            // Make Filltering Option Raedy
            List<JobType> jobTypes = _context.JobType.ToList();
            ViewBag.JobsType = jobTypes;

            List<Level> joblevels = _context.Level.ToList();
            ViewBag.JobsLevel = joblevels;


            List<Category> jobcategory = _context.Category.ToList();
            ViewBag.JobsCategory = jobcategory;

            List<PayRange> jobpay = _context.PayRange.Where(x => x.Minumum >= 200).ToList();
            ViewBag.JobsPays = jobpay;

            //************************************************************
            //Get Jobs From Web Site
           
            var company = _context.Company.DefaultIfEmpty().ToList();
            var level = _context.Level.DefaultIfEmpty().ToList();
            var pay = _context.PayRange.DefaultIfEmpty().ToList();
            var type = _context.JobType.DefaultIfEmpty().ToList();
          

            var innerJoinForJobs = from com in company
                                   join ads in jobs on com.CompanyId equals ads.CompanyId
                                   join l in level on ads.LevelId equals l.LevelId
                                   join p in pay on ads.PayRangeId equals p.PayRangeId
                                   join ty in type on ads.JobTypeId equals ty.JopTypeId
                                   join t in title on ads.JobTitleId equals t.JobTitleId

                                   select new CompanyJobs
                                   {
                                       company = com,
                                       JobAds = ads,
                                       level = l,
                                       type = ty,
                                       titles = t,
                                       payments = p

                                   };
            return View("Jobs", innerJoinForJobs);
        }

        public IActionResult Services()
        {
            // Make Filltering Option Raedy
            List<ServiceType> serviceTypes = _context.ServiceType.ToList();
            ViewBag.ServiceType = serviceTypes;


            //Get Jobs From Web Site
            var service = _context.Service.DefaultIfEmpty().ToList();
            var types = _context.ServiceType.DefaultIfEmpty().ToList();
            var pays = _context.PayRange.DefaultIfEmpty().ToList();
            var customer = _context.Customer.DefaultIfEmpty().ToList();
            var logins = _context.Login.DefaultIfEmpty().ToList();


            var innerJoinForService = from ser in service
                                      join ty in types on ser.ServiceTypeId equals ty.ServiceTypeId
                                      join p in pays on ser.PayRangeId equals p.PayRangeId
                                      join c in customer on ser.CustomerId equals c.CustomerId
                                      join l in logins on c.CustomerId equals l.CustomerId

                                      select new AvailableService
                                      {
                                          customer = c,
                                          service = ser,

                                          type = ty,

                                          payments = p,
                                          logins = l

                                      };
            return View(innerJoinForService);
        }


        public IActionResult Advertise()
        {
            return View();
        }

        public IActionResult CompanyProfile(int id)
        {



            ViewBag.Customers = _context.CustomerFollowCompany.Where(x=>x.CompanyId==id).Count();
            ViewBag.Employee = _context.CompanyEmployee.Where(x => x.CompanyId == id).Count();
            ViewBag.Jobs = _context.EmploymentAd.Where(x => x.CompanyId == id).Count();
            List <CustomerQuery> querys = _context.CustomerQuery.ToList();
            ViewBag.Query = querys;


            var companyInfo = _context.Company.Where(recored => recored.CompanyId == id).SingleOrDefault();
            if (companyInfo == null)
            {
                return NotFound();
            }
            else
            {
                return View(companyInfo);
            }
        }















    }
}
