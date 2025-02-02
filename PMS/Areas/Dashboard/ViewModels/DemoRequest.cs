using System;
using System.Web;
using System.Linq;
using PMS.ViewModels;
using System.Collections.Generic;
using Microsoft.AspNet.Identity.EntityFramework;

namespace PMS.Areas.Dashboard.ViewModels
{
    public class DemoRequest
    {
        public int Id { get; set; } // Primary key
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime RequestedAt { get; set; }
    }
}