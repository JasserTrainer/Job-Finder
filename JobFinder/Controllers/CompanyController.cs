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
    public class CompanyController : Controller
    {
        private readonly JobFinderContext _context;
        private readonly IWebHostEnvironment _env;
        public static int cpmId = 0;

        public CompanyController(JobFinderContext jobFinderContext, IWebHostEnvironment webHostEnvironment)
        {
            _context = jobFinderContext;
            _env = webHostEnvironment;
        }
        public IActionResult Index()
        {

            var companyInfo = _context.Company.Where(recored => recored.AdminId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (companyInfo != null)
            {
                cpmId =companyInfo.CompanyId;
            }
           
            int? id = HttpContext.Session.GetInt32("Id");
            if (id == null)
            {
                return NotFound();
            }
            else
            {
                ViewBag.cid = id;

                ViewBag.employ = _context.CompanyEmployee.Where(c=>c.CompanyId == cpmId).Count();
                ViewBag.jads = _context.EmploymentAd.Where(c => c.CompanyId == cpmId).Count();
                ViewBag.Jobs = _context.CustomerFollowCompany.Where(c => c.CompanyId == cpmId).Count();


                //Get Last Application For Company Jobs

                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(cio=> cio.CompanyId== cpmId).ToList();
                var company = _context.Company.DefaultIfEmpty().Where(cio => cio.CompanyId == cpmId).ToList();
                var customers = _context.Customer.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();
                var status = _context.JobApplicationStatus.DefaultIfEmpty().ToList();
                var apps = _context.CustomerJobs.DefaultIfEmpty().ToList();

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

            
        }
        public IActionResult Profile()
        {
            var companyInfo = _context.Company.Where(recored => recored.AdminId == HttpContext.Session.GetInt32("Id")).SingleOrDefault();
            if (companyInfo == null)
            {
                return NotFound();
            }
            else
            {
                return View("Dashbord",companyInfo);
            }

            
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(String address,IFormFile imageforProfile, IFormFile videoforcompany, String pio)
        {
            if (imageforProfile != null && videoforcompany != null)
            {
                String wRootPath = _env.WebRootPath;
                String videofileName = Guid.NewGuid().ToString() + "1" + videoforcompany.FileName;
                String imagefileName = Guid.NewGuid().ToString() + "1" + imageforProfile.FileName;
                var path2 = Path.Combine(wRootPath + "/Uploads", videofileName);
                var path1 = Path.Combine(wRootPath + "/Uploads", imagefileName);
                using (var filestream = new FileStream(path1, FileMode.Create))
                {
                    await imageforProfile.CopyToAsync(filestream);
                }



                var companyAccount = _context.Company.Where(record =>
                      record.CompanyId == cpmId).FirstOrDefault();
                using (var filestream2 = new FileStream(path2, FileMode.Create))
                {
                    await videoforcompany.CopyToAsync(filestream2);
                }
                if (companyAccount != null)
                {
                    companyAccount.Address = address;
                    companyAccount.Pio = pio;
                    companyAccount.PreviewVideoPath = videofileName;
                    companyAccount.ProfileImage = imagefileName;
                    companyAccount.LastUpdate = DateTime.Now;
                    _context.Company.Update(companyAccount);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Company");
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                var companyAccount = _context.Company.Where(record =>
                      record.CompanyId == cpmId).FirstOrDefault();
                if (companyAccount != null)
                {
                      companyAccount.Address = address;
                      companyAccount.Pio = pio;
                      companyAccount.LastUpdate = DateTime.Now;
                    _context.Company.Update(companyAccount);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "Company");
                }
                else
                {
                    return NotFound();
                }

            }
                
               
            
        }
        
        public IActionResult UsersMassages()
        {
            //Get Users Query And Question For Company
            var customers = _context.Customer.DefaultIfEmpty().ToList();
            var company = _context.Company.DefaultIfEmpty().Where(x=> x.CompanyId == cpmId).ToList();
            var massage = _context.CustomerQuery.DefaultIfEmpty().ToList();
            var logins = _context.Login.DefaultIfEmpty().ToList();

            var innerJoinForQuery = from com in company
                                    join mas in massage on com.CompanyId equals mas.CompanyId
                                    join cus in customers on mas.CustomerId equals cus.CustomerId
                                    join l in logins on cus.CustomerId equals l.CustomerId

                                    select new CompanyQueryMassages
                                    {
                                        Company = com,
                                        Customer = cus,
                                        CustomerQuery = mas,
                                        login =l
                                   };
            return View(innerJoinForQuery);
        }


        public IActionResult PostJob()
        {
            List<JobType> jobTypes = _context.JobType.ToList();
            ViewBag.JobsType = jobTypes;
            List<JobTitle> jobTitle = _context.JobTitle.ToList();
            ViewBag.JobsTitle = jobTitle;
            List<PayRange> jobpays = _context.PayRange.ToList();
            ViewBag.JobsPay = jobpays;
            List<Level> joblevel = _context.Level.ToList();
            ViewBag.JobsLevel = joblevel;
           
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PostJob(int title,int type,int payRange,int level,bool isHaveExame,String Description)
        {
            int compantId=0;
            var companyAccount = _context.Company.Where(record =>
                     record.AdminId == HttpContext.Session.GetInt32("Id")).FirstOrDefault();
            if (companyAccount != null)
            {
                compantId = companyAccount.CompanyId;
            }
            else
            {

            }
           if (isHaveExame)
            {
                EmploymentAd newAds = new EmploymentAd();
                newAds.CompanyId = compantId;
                newAds.CreationDate = DateTime.Now;
                newAds.Description = Description;
                newAds.IsHaveExam = true;
                newAds.IsActive = false;
                newAds.JobTitleId = title;
                newAds.JobTypeId = type;
                newAds.PayRangeId = payRange;
                newAds.LevelId = level;

                _context.EmploymentAd.Add(newAds);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Company");

            }
            else
            {
                EmploymentAd newAds = new EmploymentAd();
                newAds.CompanyId = compantId;
                newAds.CreationDate = DateTime.Now;
                newAds.Description = Description;
                newAds.IsHaveExam = false;
                newAds.IsActive = true;
                newAds.JobTitleId = title;
                newAds.JobTypeId = type;
                newAds.PayRangeId = payRange;
                newAds.LevelId = level;

                _context.EmploymentAd.Add(newAds);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Company");
            }
           
        }

        public IActionResult JobAds()
        {
            //Get Jobs From Web Site
            var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(rec => rec.CompanyId == cpmId).ToList();
            var company = _context.Company.DefaultIfEmpty().Where(rec => rec.CompanyId == cpmId).ToList();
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

        
        public IActionResult JobApplicationByJobAds(int id)
        {
            int? CompanyId = cpmId;
            if (CompanyId == null)
            {
                return NotFound();
            }
            else {
                //Get Last Application For Company Jobs

                var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(x=> x.EmploymentAdId == id).ToList();
                var company = _context.Company.DefaultIfEmpty().Where(y=>y.CompanyId== CompanyId).ToList();
                var customers = _context.Customer.DefaultIfEmpty().ToList();
                var title = _context.JobTitle.DefaultIfEmpty().ToList();
                var status = _context.JobApplicationStatus.DefaultIfEmpty().ToList();
                var apps = _context.CustomerJobs.DefaultIfEmpty().ToList();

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
         }

        public IActionResult ExamsHistory()
        {
            //Get Exams From Web Site By Company Id
            var jobs = _context.EmploymentAd.DefaultIfEmpty().Where(rec => rec.CompanyId == cpmId).ToList();
            var level = _context.Level.DefaultIfEmpty().ToList();
            var exam = _context.Exam.DefaultIfEmpty().ToList();
            
            var title = _context.JobTitle.DefaultIfEmpty().ToList();

            var innerJoinForExam = from j in jobs
                                   join tit in title on j.JobTitleId equals tit.JobTitleId
                                   join l in level on j.LevelId equals l.LevelId
                                   join e in exam on j.ExamId equals e.ExamId


                                   select new CompanyExam
                                   {
                                       EmploymentAd = j,
                                       Level = l,
                                       Exam = e,
                                       JobTitle=tit
        

                                   };
            return View(innerJoinForExam);
            
        }

        public IActionResult EditJobAds(int id)
        {
              ViewBag.adId = id;
              List<PayRange> jobpays = _context.PayRange.ToList();
              ViewBag.JobsPay = jobpays;
              List<Level> joblevel = _context.Level.ToList();
              ViewBag.JobsLevel = joblevel;
            return View();
        }
        [HttpPost]
        public IActionResult EditJobAds(int adsId,int payRange, int level,String Description, bool isHaveExam)
        {

            var appInfo = _context.EmploymentAd.Where(recored => recored.EmploymentAdId == adsId).SingleOrDefault();
            if (appInfo == null)
            {
                return NotFound();
            }
            else
            {
                // update data 
                   appInfo.PayRangeId= payRange;
                  appInfo.LevelId = level;
                  appInfo.Description = Description;
                  appInfo.IsHaveExam= isHaveExam;
                

                _context.EmploymentAd.Update(appInfo);
                 _context.SaveChanges();
                return RedirectToAction("Index");
            }
        }

        public IActionResult AddNewExam(int id)
        {
            var JobInfo = _context.EmploymentAd.Where(recored => recored.EmploymentAdId == id).SingleOrDefault();
            if (JobInfo == null)
            {
                return NotFound();
            }
            else
            {
                ViewBag.jobAdId = id;
                return View();
            }

        }
        [HttpPost]
        public async Task<IActionResult> AddNewExam(String tit,int dur,int sum,String notes,int  pass,int ids)
        {
            Exam exam = new Exam();
            exam.Title = tit;
            exam.Notes = notes;
            exam.PassMark = pass;
            exam.QuestionSum = sum;
            exam.Time = dur;
            _context.Exam.Add(exam);
            await _context.SaveChangesAsync();

            //Update Employment AD By Adding The Exam Id 

            var JobInfo = _context.EmploymentAd.Where(recored => recored.EmploymentAdId == ids).SingleOrDefault();
            if (JobInfo == null)
            {
                return NotFound();
            }
            else
            {
                JobInfo.ExamId= _context.Exam.OrderByDescending(x => x.ExamId)
                    .FirstOrDefault().ExamId;
                _context.EmploymentAd.Update(JobInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction("JobAds");
            }

           

        }

        public IActionResult CandicateProfile(int id)
        {


            var cusInfo = _context.Customer.Where(recored => recored.CustomerId == id).SingleOrDefault();
            if (cusInfo == null)
            {
                return NotFound();
            }
            else
            {
                //get All User Info To Fill Profile screen

                // personal Info 

                //Skills 


                var usersSkills = _context.CustomerSkills.Where(rec => rec.CustomerId == id).DefaultIfEmpty().ToList();
                var usersInfo = _context.Customer.Where(rec => rec.CustomerId == id).DefaultIfEmpty().ToList();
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
                var usersbadge = _context.CustomerBadge.Where(rec => rec.CustomerId == id).DefaultIfEmpty().ToList();
                var usersInfo2 = _context.Customer.Where(rec => rec.CustomerId == id).DefaultIfEmpty().ToList();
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
                List<SocialMediaLinks> socials = _context.SocialMediaLinks.Where(rec => rec.CustomerId == id).ToList();
                ViewBag.Funds3 = socials;
                //Experinces
                List<CustomerExperinces> experinces = _context.CustomerExperinces.Where(rec => rec.CustomerId == id).ToList();
                ViewBag.Funds4 = experinces;

                List<Login> logins = _context.Login.Where(rec => rec.CustomerId == id).ToList();
                ViewBag.Funds5 = logins;

                return View(cusInfo);
            }
        }


        public IActionResult ResponseCandicate(int id)
        {
            ViewBag.appId = id;

           
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResponseCandicate(int applicationId,int status, String resp)
        {

            var appInfo = _context.CustomerJobs.Where(recored => recored.CustomerJobsId == applicationId).SingleOrDefault();
            if (appInfo == null)
            {
                return NotFound();
            }
            else
            {
                // update data 
                appInfo.JobApplicationStatusId = 4;
                appInfo.Notes = resp;
                appInfo.LastUpdate=DateTime.Now;

                _context.CustomerJobs.Update(appInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            
        }

        public IActionResult FillExamQuestion(int id)
        {
            ViewBag.examId = id;

            return View();
        }
        public IActionResult FillExamQuestionContinue()
        {
            ViewBag.examId = HttpContext.Session.GetInt32("examId");

            return View("FillExamQuestion");
        }
        [HttpPost]
        public async Task<IActionResult> FillExamQuestion(int examid,String ques,String ans,String op1,String op2 , String op3)
        {
            Options examOptions = new Options();
            examOptions.ExamId = examid;
            examOptions.Text = ques;
            examOptions.CorrectAnswer = ans;
            examOptions.Answer1 = op1;
            examOptions.Answer2= op2;
            examOptions.Answer3 = op3;
            examOptions.ImagePath = null;

            _context.Options.Add(examOptions);
            await _context.SaveChangesAsync();

            var examInfo = _context.Exam.Where(recored => recored.ExamId == examid).SingleOrDefault();
            if (examInfo == null)
            {
                return NotFound();
            }
            else
            {
                if(_context.Options.Where(o=> o.ExamId== examid).Count() < examInfo.QuestionSum)
                {
                    HttpContext.Session.SetInt32("examId", examid);
                    return RedirectToAction("FillExamQuestionContinue");
                }
                else if(_context.Options.Where(o => o.ExamId == examid).Count() == examInfo.QuestionSum)
                {
                    var jobInfo = _context.EmploymentAd.Where(recored => recored.ExamId == examid).SingleOrDefault();
                    if(jobInfo == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        jobInfo.IsActive = true;
                       
                        _context.EmploymentAd.Update(jobInfo);
                        await _context.SaveChangesAsync();
                        return RedirectToAction("JobAds");
                    }
                }
                else
                {
                    return NotFound();
                }
            }
            
            
        }
        public IActionResult ExamsQuestionsAndAnswers(int id) {

            var exams = _context.Options.DefaultIfEmpty().Where(recored => recored.ExamId == id).ToList();

            
            if (exams == null)
            {
                return NotFound();
            }
            else
            {


                return View("ExamsSummary", exams);
            }
           
        }
        // optional Functionality
        public IActionResult EmployeeOfCompany()
        {

            return View();
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index","Home");
        }
    }
}
