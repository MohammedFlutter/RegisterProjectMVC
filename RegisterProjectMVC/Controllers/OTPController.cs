using Microsoft.AspNetCore.Mvc;

using RegisterProjectMVC.Services;
using System.Composition;

namespace RegisterProjectMVC.Controllers
{
    public class OTPController : Controller
    {
        // Step 1: Show email form
        public ActionResult RequestOtp()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> RequestOtp(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Please enter an email address.";
                return View();
            }

            // Generate a 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();

            HttpContext.Session.SetString("OTP", otp);
            HttpContext.Session.SetString("Email", email);
            HttpContext.Session.SetString("OtpExpiry", DateTime.Now.AddMinutes(5).ToString());

         
        

            // Send OTP via MailKit
            await EmailService.SendOtpEmailAsync(email, otp);

            TempData["Message"] = "OTP has been sent to your email.";
            return RedirectToAction("VerifyOtp");
        }

        // Step 2: Verify OTP
        public ActionResult VerifyOtp()
        {
            ViewBag.Message = TempData["Message"];
            return View();
        }

        [HttpPost]
        public ActionResult VerifyOtp(string otp)
        {
            var savedOtp = HttpContext.Session.GetString( "OTP") as string;
            if( DateTime.TryParse(HttpContext.Session.GetString("OtpExpiry") ,  out DateTime expiry))

            if (expiry == null || DateTime.Now > expiry)
            {
                ViewBag.Error = "OTP expired. Please request a new one.";
                return View();
            }

            if (otp == savedOtp)
            {
                ViewBag.Success = "Email verified successfully!";
                // Clear OTP data
                HttpContext.Session.Remove("OTP");
                HttpContext.Session.Remove("OtpExpiry");
                return View();
            }

            ViewBag.Error = "Invalid OTP. Please try again.";
            return View();
        }
    }

    }
