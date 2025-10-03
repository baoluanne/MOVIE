using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using MOVIE.Models;
using System;
using System.Linq;

namespace MOVIE
{
    public class LoginState
    {
        public static bool IsLogged(string User)
        {
            MOVIEContext db = new();
            return db.Accounts.Where(a => a.Username == User).Any();
        }

        public static Account UserAcc(string User)
        {
            MOVIEContext db = new();
            return db.Accounts.SingleOrDefault(a => a.Username == User);
        }


        /*  public static void ResetLoginState()
          {
              IsLogged = false;
              UserAcc = null;
          }*/

        /*  WrongPassNum = 0;
          WrongPassCD = DateTime.Now;
      }*/

       /* public static void SetLoginState(Account _user)
        {
            IsLogged = true;
            UserAcc = _user;
           *//* WrongPassNum = 0;
            WrongPassCD = DateTime.Now;*//*
        }*/



        /*public static bool CheckCoolDown()
        {
            return DateTime.Now < WrongPassCD;
        }

        public static void SetWrongPassCD(int seconds)
        {
            WrongPassCD = DateTime.Now.AddSeconds(seconds);
        }
    }*/
    }
    public class CheckAdminRole : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string userName = context.HttpContext.Session.GetString("Username");
            Account UserAcc = LoginState.UserAcc(userName);
            if (context.HttpContext.Session.GetString("Role") == null || !context.HttpContext.Session.GetString("Role").Equals("Admin") ||UserAcc.Role != "Admin")
            {
                context.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        {"Controller","Admin"},
                        {"Action","Index"}
                    });
            }
        }
    }

    public class Authentication : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("Username") == null)
            {
                context.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        {"Controller","Account" },
                        {"Action","Login"}
                    });
            }
        }
    }
}
