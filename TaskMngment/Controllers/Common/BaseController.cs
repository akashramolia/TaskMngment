using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace TaskMngment.Controllers.Common
{
    public class BaseController : Controller
    {
        protected string GetUserName()
        {
            return this.User.Claims
                .Where(c => c.Type.Equals(ClaimTypes.Name, StringComparison.InvariantCultureIgnoreCase))
                .Select(c => c.Value)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the user identifier.z
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        protected string UserId
        {
            get
            {
                string value = this.User.Claims.Where(c => c.Type.Contains("nameidentifier")).Select(c => c.Value).FirstOrDefault();

                return value;
            }
        }

        protected IEnumerable<string> RoleId
        {
            get
            {
                var value = this.User.Claims.Where(c => c.Type.Contains("role")).Select(c => c.Value);
                return value;
            }
        }
    }
}
