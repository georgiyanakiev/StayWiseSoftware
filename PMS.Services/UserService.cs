using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using PMS.Data;
using PMS.Entities;
using System;

namespace PMS.Services
{
    public class UserService
    {
        public void AssignAdminRole(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId), "User ID cannot be null or empty.");

            using (var context = new PMSContext())
            {
                var userManager = new PMSUserManager(new UserStore<PMSUser>(context));
                if (!userManager.IsInRole(userId, "Admin"))
                {
                    userManager.AddToRole(userId, "Admin");
                }

                if (!userManager.IsInRole(userId, "User"))
                {
                    userManager.AddToRole(userId, "User");
                }

                if (!userManager.IsInRole(userId, "Guest"))
                {
                    userManager.AddToRole(userId, "Guest");
                }
            }
        }

        // Other user-related services can be added here in the future
    }
}
