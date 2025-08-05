using JobFinder.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace JobFinder.Controllers
{
    public class UserController : Controller
    {
        private readonly JobFinderContext _context;
        private readonly IWebHostEnvironment _env;
        public UserController(JobFinderContext jobFinderContext, IWebHostEnvironment webHostEnvironment)
        {
               _context = jobFinderContext;
               _env = webHostEnvironment;
        }

        public static List<Options> currentExam=new List<Options>();
        public static List<String> userAnswer = new List<string>();
        public static int examIndexPointer = 0;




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


        [HttpPost]
        public IActionResult SearchByNameAndPublishDate(String queryText, int? dateQuery)
        {
            var title = _context.JobTitle.DefaultIfEmpty().ToList();
            var jobs = _context.EmploymentAd.DefaultIfEmpty().ToList();
            //Just Text
            //.Where(x => GetIso8601WeekOfYear(x.Date) == GetIso8601WeekOfYear(DateTime.Now));
            if (dateQuery == null)
            {
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //Text and Today
            else if (dateQuery == 1)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.IsActive == true && e.CreationDate.Date == DateTime.Now.Date).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //YestarDay
            else if (dateQuery == 2)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.IsActive == true && e.CreationDate >= DateTime.Now.AddDays(-1)).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //With In Week
            else if (dateQuery == 3)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.IsActive == true && e.CreationDate >= DateTime.Now.AddDays(-7)).ToList();
                title = _context.JobTitle.DefaultIfEmpty().Where(record => record.Title.Contains(queryText)).ToList();
            }
            //With In Month
            else if (dateQuery == 4)
            {
                jobs = _context.EmploymentAd.DefaultIfEmpty().Where(e => e.IsActive==true && e.CreationDate.AddMonths(0) <= DateTime.Now.AddMonths(-1) ).ToList();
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
        [HttpPost]
        public IActionResult SearchForJobByTextAndType(int? typeId, String queryText)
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
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(rec => rec.IsActive == true).ToList();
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
                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(rec => rec.IsActive == true).ToList();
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


        public IActionResult Jobs()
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
        public IActionResult FillteringJob(int? typesId, int? levelId, int? payId)
        {
            if (typesId == null && levelId == null && payId == null)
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
            else if (typesId == null && levelId == null && payId != null)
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
                var pay = _context.PayRange.DefaultIfEmpty().Where(e => e.PayRangeId == payId).ToList();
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
                var level = _context.Level.DefaultIfEmpty().Where(e => e.LevelId == levelId).ToList();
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
                var type = _context.JobType.DefaultIfEmpty().Where(e => e.JopTypeId == typesId).ToList();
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
                var level = _context.Level.DefaultIfEmpty().Where(x => x.LevelId == levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(x => x.PayRangeId == payId).ToList();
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
                var pay = _context.PayRange.DefaultIfEmpty().Where(x => x.PayRangeId == payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x => x.JopTypeId == typesId).ToList();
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
                var level = _context.Level.DefaultIfEmpty().Where(x => x.LevelId == levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x => x.JopTypeId == typesId).ToList();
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
                var level = _context.Level.DefaultIfEmpty().Where(x => x.LevelId == levelId).ToList();
                var pay = _context.PayRange.DefaultIfEmpty().Where(x => x.PayRangeId == payId).ToList();
                var type = _context.JobType.DefaultIfEmpty().Where(x => x.JopTypeId == typesId).ToList();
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
            var logins=_context.Login.DefaultIfEmpty().ToList();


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
                                          logins=l

                                      };
            return View(innerJoinForService);
        }

        public IActionResult Advertise()
        {
            return View();
        }

        public IActionResult CompanyProfile(int id)
        {



            ViewBag.Customers = _context.CustomerFollowCompany.Where(x => x.CompanyId == id).Count();
            ViewBag.Employee = _context.CompanyEmployee.Where(x => x.CompanyId == id).Count();
            ViewBag.Jobs = _context.EmploymentAd.Where(x => x.CompanyId == id).Count();
            List<CustomerQuery> querys = _context.CustomerQuery.ToList();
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

        public IActionResult FollowCompany(int id)
        {
            CustomerFollowCompany customerFollow = new CustomerFollowCompany();
            customerFollow.CompanyId = id;
            customerFollow.CustomerId = HttpContext.Session.GetInt32("Id");

            _context.CustomerFollowCompany.Add(customerFollow);
            _context.SaveChanges();

            return RedirectToAction("CompanyProfile");
        }
        [HttpPost]
        public async Task<IActionResult> SendQuery(int id,String text)
        {
            CustomerQuery customerQuery=new CustomerQuery();
            customerQuery.CompanyId = id;
            customerQuery.QueryText = text;
            customerQuery.CustomerId = HttpContext.Session.GetInt32("Id");
            customerQuery.CreationDate=DateTime.Now;


            _context.CustomerQuery.Add(customerQuery);
            await _context.SaveChangesAsync();

            return RedirectToAction("CompanyProfile");

        }

        public async Task<IActionResult> Exam(int id)
        {
            List<Options> options = _context.Options.Where(recprd => recprd.ExamId == id).ToList();

            currentExam = options;


            CustomerExam customerExam = new CustomerExam();
            customerExam.ExamId = id;
            customerExam.CustomerId = HttpContext.Session.GetInt32("Id");

            HttpContext.Session.SetInt32("ExamId", id);

            _context.CustomerExam.Add(customerExam);
            await _context.SaveChangesAsync();

            return RedirectToAction("ExamContent");

        }


        [HttpPost]
        public async Task<IActionResult> UpdateProfileImage(IFormFile Image)
        {
            var cusInfo = _context.Customer.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (cusInfo == null)
            {
                return NotFound();
            }
            else
            {
                if (Image != null)
                {
                    String wRootPath = _env.WebRootPath;
                    String fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path1 = Path.Combine(wRootPath + "/Uploads", fileName);

                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        await Image.CopyToAsync(filestream);
                    }
                    cusInfo.ProfileImagePath = fileName;
                    cusInfo.LastUpdate = DateTime.Now;
                    _context.Customer.Update(cusInfo);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Settings");
                }
                else
                {
                    return RedirectToAction("Settings");
                }
            }
        }



        [HttpPost]
        public async Task<IActionResult> UpdateProfileInformation(String address, String jobTitle, String pio, String phone)
        {
            var cusInfo = _context.Customer.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (cusInfo == null)
            {
                return NotFound();
            }
            else
            {

                cusInfo.Address = address;
                cusInfo.Pio = pio;
                cusInfo.PhoneNumber = phone;
                cusInfo.JobTitle = jobTitle;
                cusInfo.LastUpdate = DateTime.Now;
                _context.Customer.Update(cusInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction("Settings");

            }
        }
        public IActionResult ExamContent()
           {
            ViewBag.Index = examIndexPointer;
            ViewBag.Text = "Next";
            return View("Exam",currentExam.ElementAt(0));
            }

        [HttpPost]
        public IActionResult IncreaseExamIndex(int id,string Answer)
        {
            userAnswer.Insert(examIndexPointer, Answer);
            if (userAnswer.Count() == currentExam.Count())
            {
                return Redirect("SubmitExamAndSendJobApplication");
            }
            if((examIndexPointer+3)>currentExam.Count())
            {
                ++examIndexPointer;

                ViewBag.Index = examIndexPointer;
                ViewBag.IsFinish = true;
                ViewBag.Text = "Submit And Finish";
                userAnswer.Count();
                return View("Exam", currentExam.ElementAt(examIndexPointer));

            }
            else
            {
                ++examIndexPointer;

                ViewBag.Index = examIndexPointer;
                ViewBag.IsFinish = false;
                ViewBag.Text = "Next";
                userAnswer.Count();
                return View("Exam", currentExam.ElementAt(examIndexPointer));

            }
           
        }

        
        public IActionResult SubmitExamAndSendJobApplication()
        {
           int result =0;
           for(int i = 0; i < userAnswer.Count; i++)
            {
                if(userAnswer.ElementAt(i) == currentExam.ElementAt(i).CorrectAnswer)
                {
                    result++;
                }
            }

            var examInfo = _context.Exam.Where(recored => recored.ExamId == HttpContext.Session.GetInt32("ExamId")).SingleOrDefault();
            if (examInfo == null)
            {
                return RedirectToAction("Index");
            }
            else
            {
                int weightOfMark = 0;
                weightOfMark =(int) examInfo.PassMark / examInfo.QuestionSum;
                result*=weightOfMark;
                if(result>= examInfo.PassMark)
                {

                    CustomerJobs jobs = new CustomerJobs();
                    jobs.CustomerId = (long)HttpContext.Session.GetInt32("Id");
                    jobs.EmploymentId = _context.EmploymentAd.Where(e => e.ExamId == HttpContext.Session.GetInt32("ExamId"))
                    .FirstOrDefault().EmploymentAdId;
                    jobs.JobApplicationStatusId = 1;
                    jobs.LastUpdate = DateTime.Now;

                    _context.CustomerJobs.Add(jobs);
                    _context.SaveChanges();

                    return RedirectToAction("MyJobApplications");
                }
                else
                {
                    return RedirectToAction("Error");
                }
               
            }

        }

        public IActionResult Error()
        {
            return View();
        }
        public IActionResult Profile()
        {


            var cusInfo = _context.Customer.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (cusInfo == null)
            {
                return NotFound();
            }
            else
            {
                //get All User Info To Fill Profile screen

                // personal Info 

                //Skills 


                var usersSkills = _context.CustomerSkills.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).DefaultIfEmpty().ToList();
                var usersInfo = _context.Customer.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).DefaultIfEmpty().ToList();
                var skillsType = _context.SkillsType.DefaultIfEmpty().ToList();
                var innerJoin = from customer in usersInfo
                                join s in usersSkills on customer.CustomerId equals s.CustomerId
                                join t in skillsType on s.SkillsTypeId equals t.SkillsTypeId
                                select new UserSkills
                                {
                                    customers = customer,
                                    skills = s,
                                    types = t

                                };
                ViewBag.Funds1 = innerJoin;
                //Badge
                var usersbadge = _context.CustomerBadge.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).DefaultIfEmpty().ToList();
                var usersInfo2 = _context.Customer.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).DefaultIfEmpty().ToList();
                var badgeType = _context.SkillsBadge.DefaultIfEmpty().ToList();
                var innerJoin2 = from customer in usersInfo2
                                 join s in usersbadge on customer.CustomerId equals s.CustomerId
                                 join t in badgeType on s.SkillsBadgeId equals t.SkillsBadgeId
                                 select new UserBadge
                                 {
                                     customers = customer,
                                     skills = s,
                                     types = t

                                 };
                ViewBag.Funds2 = innerJoin2;
                //Social Links
                List<SocialMediaLinks> socials = _context.SocialMediaLinks.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).ToList();
                ViewBag.Funds3 = socials;
                //Experinces
                List<CustomerExperinces> experinces = _context.CustomerExperinces.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).ToList();
                ViewBag.Funds4 = experinces;

                List<Login> logins = _context.Login.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).ToList();
                ViewBag.Funds5 = logins;

                return View(cusInfo);
            }

        }

        public IActionResult Settings()
        {
            var cusInfo = _context.Customer.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (cusInfo == null)
            {
                return NotFound();
            }
            else
            {
                return View(cusInfo);
            }
        }


        public IActionResult Blog()
        {
            //Get User Post Inside Web site Blog
            var usersPost = _context.Post.DefaultIfEmpty().ToList();
            var usersInfo = _context.Customer.DefaultIfEmpty().ToList();
            var innerJoinForPost = from customer in usersInfo
                            join post in usersPost
                            on customer.CustomerId equals post.CustomerId

                            select new UserPost
                            {
                                customers = customer,
                                posts = post,

                            };
            //Get Comment On each Post Inside Web site Blog
            var usersComment = _context.PostComment.DefaultIfEmpty().ToList();
           
            var innerJoinForComment = from customer in usersInfo
                                   join comment in usersComment
                                   on customer.CustomerId equals comment.CustomerId

                                   select new UserComment
                                   {
                                       customers = customer,
                                       comments=comment,

                                   };

            List<PostLike> likes = _context.PostLike.ToList();
            ViewBag.PostLikes = likes;
            ViewBag.cusId = HttpContext.Session.GetInt32("Id");
            return View(Tuple.Create(innerJoinForPost, innerJoinForComment));
        }
        
        [HttpPost]
        public IActionResult PostComment(int postId,String text)
        {
            PostComment comment = new PostComment();
            comment.PostId=postId;
            comment.CustomerId = (long)HttpContext.Session.GetInt32("Id");
            comment.Comment=text;

            _context.PostComment.Add(comment);
            _context.SaveChanges();
            return RedirectToAction("Blog");
        }


        public IActionResult DeleteService(int id)
        {
            var serviceInfo = _context.Service.Where(recored => recored.ServiceId == id).SingleOrDefault();
            if (serviceInfo == null)
            { 
                return NotFound();
            }
            else
            {
                _context.Service.Remove(serviceInfo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }


        public IActionResult DeleteCustomerSkills(int id)
        {
            var skillInfo = _context.CustomerSkills.Where(recored => recored.CustomerSkillsId == id).SingleOrDefault();
            if (skillInfo == null)
            {
                return NotFound();
            }
            else
            {
                _context.CustomerSkills.Remove(skillInfo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }


        public IActionResult DeleteCustomerExperinces(int id)
        {
            var expInfo = _context.CustomerExperinces.Where(recored => recored.CustomerExperincesId == id).SingleOrDefault();
            if (expInfo == null)
            {
                return NotFound();
            }
            else
            {
                _context.CustomerExperinces.Remove(expInfo);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        public IActionResult UnlikePost(int id)
        {
            int postId = id;
            var postInfo = _context.PostLike.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id") && recored.PostId==postId).SingleOrDefault();
            if (postInfo == null)
            {
                PostLike like = new PostLike();
                like.PostId = postId;
                like.CustomerId = HttpContext.Session.GetInt32("Id");

                _context.PostLike.Add(like);
                _context.SaveChanges();
                return RedirectToAction("Blog");
            }
            else
            {
                _context.PostLike.Remove(postInfo);
                _context.SaveChanges();
                return RedirectToAction("Blog");
            }
          
            
        }
        [HttpPost]
        public async Task<IActionResult> PublishPost(String body, IFormFile Image)
        {
            if (Image != null)
            {
                String wRootPath = _env.WebRootPath;
               
                String fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                var path1 = Path.Combine(wRootPath + "/Uploads", fileName);
              
                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await Image.CopyToAsync(filestream);
                }

                Post post =new Post();
                post.CustomerId =(long)HttpContext.Session.GetInt32("Id");
                post.LastUpdate = DateTime.Now;
                post.CreationDate= DateTime.Now;
                post.SharedImagePath = fileName;
                post.Body = body;

                _context.Post.Add(post);
                _context.SaveChanges();
                return RedirectToAction("Blog");
            }
            else
            {
                Post post = new Post();
                post.CustomerId = (long)HttpContext.Session.GetInt32("Id");
                post.LastUpdate = DateTime.Now;
                post.CreationDate = DateTime.Now;
                post.Body = body;

                _context.Post.Add(post);
                _context.SaveChanges();
                return RedirectToAction("Blog");
            }
                
        }
        public IActionResult Upgrade()
        {
            return View();
        }

        public IActionResult PayForUpgradeAndSaveCompanyProfile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PayForUpgradeAndSaveCompanyProfile(double amount,String card,String cvv
            ,String companyName,String pio,String address,String email,String year, IFormFile Image, IFormFile Video
            ,String password)
        {
            var payment = _context.PaymentMethod.Where(recored => recored.CardNumber==card && 
            recored.Cvv==cvv && recored.Balance >= amount).SingleOrDefault();
            if (payment == null)
            {
                return View("Error");
            }
            else
            {
                Company company= new Company();
                if (Image != null && Video != null)
                {
                    String wRootPath = _env.WebRootPath;
                    String videofileName = Guid.NewGuid().ToString() + "_" + Video.FileName;
                    String fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                    var path1 = Path.Combine(wRootPath + "/Uploads", fileName);
                    var path2 = Path.Combine(wRootPath + "/Uploads", videofileName);
                    using (var filestream = new FileStream(path1, FileMode.Create))
                    {
                        await Image.CopyToAsync(filestream);
                    }
                    using (var filestream = new FileStream(path2, FileMode.Create))
                    {
                        await Video.CopyToAsync(filestream);
                    }

                    var cusInfo = _context.Customer.Where(recored => recored.CustomerId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
                    if (cusInfo == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        cusInfo.IsCompanyAdmin = true;
                        cusInfo.LastUpdate = DateTime.Now;
                        _context.Customer.Update(cusInfo);
                        _context.SaveChanges();

                       
                    }
                    company.Name = companyName;
                    company.Pio = pio;
                    company.Address = address;
                    company.Email = email;
                    company.AdminId = (long)HttpContext.Session.GetInt32("Id");
                    company.YearFounded = year;
                    company.PreviewVideoPath = videofileName;
                    company.ProfileImage = fileName;
                    company.CreationDate = DateTime.Now;
                    company.LastUpdate = DateTime.Now;

                    _context.Company.Add(company);
                    await _context.SaveChangesAsync();
                    //Save Login Information Comapny 
                    var logInfo = _context.Login.Where(recored => recored.Email.Equals(email) &&recored.Password.Equals(password)).SingleOrDefault();
                    if (logInfo == null)
                    {
                        Login userCredintails = new Login();
                        userCredintails.Email = email;
                        userCredintails.Password = password;
                        userCredintails.RoleTypeId = 2;
                        userCredintails.CreationDate = DateTime.Now;
                        userCredintails.LastUpdate = DateTime.Now;
                        userCredintails.CustomerId = (long)HttpContext.Session.GetInt32("Id");
                        _context.Login.Add(userCredintails);

                    }
                    else
                    {


                        logInfo.RoleTypeId = 2;

                        logInfo.LastUpdate = DateTime.Now;
                     
                        _context.Login.Update(logInfo);

                        await _context.SaveChangesAsync();
                    }
                    payment.Balance -= amount;
                    _context.PaymentMethod.Update(payment);
                    _context.SaveChanges();

                    return RedirectToAction("Login", "Home");




                }
                else
                {
                    return BadRequest();
                }
                   
            }
           
        }
        
        public IActionResult SendJobApplication(int id)
        {
            int adsId=id;
            CustomerJobs jobs = new CustomerJobs();
            jobs.CustomerId = (long)HttpContext.Session.GetInt32("Id");
            jobs.EmploymentId = adsId;
            jobs.JobApplicationStatusId = 1;
            jobs.LastUpdate = DateTime.Now;

            _context.CustomerJobs.Add(jobs);
            _context.SaveChanges    ();
            return RedirectToAction("MyJobApplications");
        }
        public IActionResult PublishService()
        {
            List<ServiceType> types = _context.ServiceType.ToList();
            ViewBag.Types = types;

            List<PayRange> pay = _context.PayRange.ToList();
            ViewBag.Pays = pay;
            return View();
        }
        [HttpPost]
        public IActionResult PublishService(int type,int pay,String description)
        {
            Service service =new Service();
            service.PayRangeId = pay;
            service.ServiceTypeId=type;
            service.Description=description;
            service.CustomerId = HttpContext.Session.GetInt32("Id");

            _context.Service.Add(service);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult MyJobApplications()
        {
            var jobs = _context.EmploymentAd.DefaultIfEmpty().ToList();
            var company = _context.Company.DefaultIfEmpty().ToList();
            var customers = _context.Customer.DefaultIfEmpty().ToList();
            var title = _context.JobTitle.DefaultIfEmpty().ToList();
            var status = _context.JobApplicationStatus.DefaultIfEmpty().ToList();
            var apps = _context.CustomerJobs.DefaultIfEmpty().Where(rec => rec.CustomerId==HttpContext.Session.GetInt32("Id")).ToList();

            var innerJoinForApps = from com in company
                                   join ads in jobs on com.CompanyId equals ads.CompanyId
                                   join t in title on ads.JobTitleId equals t.JobTitleId
                                   join a in apps on ads.EmploymentAdId equals a.EmploymentId
                                   join s in status on a.JobApplicationStatusId equals s.JobApplicationStatusId
                                   join cus in customers on a.CustomerId equals cus.CustomerId
                                   select new JobApps
                                   {
                                       companys = com,
                                       JobAds = ads,
                                       customers = cus,
                                       status = s,
                                       titles = t,
                                       applications = a

                                   };
            return View(innerJoinForApps);
        }
        public IActionResult MyServices()
        {
            //Get User Taken Services From  Web site Data base
            var usersService = _context.Service.DefaultIfEmpty().ToList();
            var usersInfo = _context.Customer.DefaultIfEmpty().Where(record=> record.CustomerId==HttpContext.Session.GetInt32("Id")).ToList();
            var serviceType = _context.ServiceType.DefaultIfEmpty().ToList();
            var servicePays = _context.PayRange.DefaultIfEmpty().ToList();


            var innerJoinForTakenService = from customer in usersInfo
                            join service in usersService
                            on customer.CustomerId equals service.CustomerId
                            join type in serviceType on service.ServiceTypeId equals type.ServiceTypeId
                            join p in servicePays on service.PayRangeId equals p.PayRangeId

                            select new TakenServices
                            {
                                customers = customer,
                                services=service,
                                serviceTypes=type,
                                pays=p

                            };
            return View(innerJoinForTakenService);
        }

        public IActionResult MyOwnService()
        {
            List<Service> ownService = _context.Service.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).ToList();
            return View(ownService);
        }
        public IActionResult AddSkills()
        {

            List<SkillsType> types = _context.SkillsType.ToList();
            ViewBag.Types = types;
            return View();
        }
        [HttpPost]
        public IActionResult AddSkills(int skillsId)
        {
            CustomerSkills customerSkills = new CustomerSkills();
            customerSkills.CustomerId = (long)HttpContext.Session.GetInt32("Id");
            customerSkills.SkillsTypeId = skillsId;
            _context.CustomerSkills.Add(customerSkills);
            _context.SaveChanges();
            return RedirectToAction("MySkills");
        }

        public IActionResult AddExper()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddExper(int start,int end,String title,String organization,String city,String description)
        {
            CustomerExperinces customerExperinces=new CustomerExperinces();
            customerExperinces.CustomerId= (long)HttpContext.Session.GetInt32("Id");
            customerExperinces.ExperinceTypeId = 2;
            customerExperinces.StartAt = start;
            customerExperinces.EndAt = end;
            customerExperinces.Title = title;
            customerExperinces.Orgnaization = organization;
            customerExperinces.City = city;
            customerExperinces.Description = description;

            _context.CustomerExperinces.Add(customerExperinces);
            _context.SaveChanges();

            return RedirectToAction("MyExper");
        }

        public IActionResult AddEducation()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddEducation(int start, int end, String title, String organization, String city, String description)
        {

            CustomerExperinces customerExperinces = new CustomerExperinces();
            customerExperinces.CustomerId = (long)HttpContext.Session.GetInt32("Id");
            customerExperinces.ExperinceTypeId = 1;
            customerExperinces.StartAt = start;
            customerExperinces.EndAt = end;
            customerExperinces.Title = title;
            customerExperinces.Orgnaization = organization;
            customerExperinces.City = city;
            customerExperinces.Description = description;

            _context.CustomerExperinces.Add(customerExperinces);
            _context.SaveChanges();

            return RedirectToAction("MyEducation");
        }

        public IActionResult MySkills()
        {
            
            //Get User Skills From Data bse
            var usersSkills = _context.CustomerSkills.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id")).ToList();
            var skillsType = _context.SkillsType.DefaultIfEmpty().ToList();
            var innerJoinForSkilss = from skil in usersSkills
                            join type in skillsType
                            on skil.SkillsTypeId equals type.SkillsTypeId

                            select new CustomerSkillsDetails
                            {
                               skills=skil,
                               skillsType=type
                            };
          
            
            return View(innerJoinForSkilss);
        }

        public IActionResult MyExper()
        {
            List<CustomerExperinces> experinces = _context.CustomerExperinces.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id") && rec.ExperinceTypeId==2).ToList();
            return View(experinces);
        }

        public IActionResult MyEducation()
        {
            List<CustomerExperinces> experinces = _context.CustomerExperinces.Where(rec => rec.CustomerId == HttpContext.Session.GetInt32("Id") && rec.ExperinceTypeId == 1).ToList();
            return View(experinces);
        }


        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }


    }
}
