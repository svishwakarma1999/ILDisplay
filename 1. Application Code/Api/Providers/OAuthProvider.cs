using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using DisplayTrackingSystem.Services;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DisplayTrackingSystem.Providers
{
  public class OAuthProvider : OAuthAuthorizationServerProvider
  {
    #region[GrantResourceOwnerCredentials]
    public override Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
    {

      return Task.Factory.StartNew(() =>
      {
        
        var userName = context.UserName;
        var password = context.Password;
          var clientid = context.ClientId;
          var status= context.ClientId;
          var userService = new UserService();
          Models.EmployeeModel user=new Models.EmployeeModel();
          if (status == null)
          {
             user = userService.ValidateUser(userName, password);
          }
       

        //Models.Users user = userService.ValidateUser(userName, password);
        if (user != null)
        {
          var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Sid, Convert.ToString(user.Loginid)),
                        new Claim(ClaimTypes.Name, user.UserFullName),
                        new Claim(ClaimTypes.Email, user.Email)

                    };
          ClaimsIdentity oAuthIdentity = new ClaimsIdentity(claims,
                      Startup.OAuthBearerOptions.AuthenticationType);

          var properties = CreateProperties(user.UserFullName, Convert.ToString(user.Loginid), user.Email, user.EmpType,user.BRANCH);
          var ticket = new AuthenticationTicket(oAuthIdentity, properties);
          context.Validated(ticket);
        }
        else
        {
          context.SetError("invalid_grant", "The user name or password is incorrect");
        }
        //  }
      });
    }
    #endregion

    #region[ValidateClientAuthentication]
    public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
    {
      if (context.ClientId == null)
        context.Validated();

      return Task.FromResult<object>(null);
    }
    #endregion

    #region[TokenEndpoint]
    public override Task TokenEndpoint(OAuthTokenEndpointContext context)
    {
      foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
      {
        context.AdditionalResponseParameters.Add(property.Key, property.Value);
      }

      return Task.FromResult<object>(null);
    }
    #endregion

    #region[CreateProperties]
    public static AuthenticationProperties CreateProperties(string UserFullName, string Loginid, string Email,string Type, string BRANCH)
    {
      IDictionary<string, string> data = new Dictionary<string, string>
            {
                {"UserFullName", UserFullName },
                {"Loginid", Loginid },
                {"EMAIL", Email },
                {"Type", Type },
                {"BRANCH", BRANCH }
            };
      return new AuthenticationProperties(data);
    }
    #endregion
  }
}

