/// To-do list
///1. Import Google Signin SDK
///2. Create new project in Google cloud API, create new user.keystore, save generated SHA1 key by computer (A) from keystore
///3. Create firebase account for new game, add firebase to app by using package name and (A) from 2
///4. Download OAuth 2.0 Web client  (auto created by Google Service) file, get client id, client secrete key
///5. Navigate to Playfab/Addon/Google, fill Google App Package ID== package name, Google OAuth Client ID == client id, Google OAuth Client Secret == client secrete key
///6. Copy link api to playfab folow by https://community.playfab.com/questions/47533/google-sign-in-error-redirect-uri-mismatchgoogle-s.html add to Authorized redirect URIs inside Web client  (auto created by Google Service) in Google cloud API
///7. Fill Google Web client Id == Google OAuth Client ID to GameManager
///8. After successfully upload aab to google play console, use generated SHA1 key by google then replace to A in Web client  (auto created by Google Service) in Google cloud API 
///9. Folow to single step for examplae:https://learn.microsoft.com/en-us/gaming/playfab/features/authentication/platform-specific-authentication/google-sign-in-unity 
///10. https://github.com/googlesamples/google-signin-unity/blob/master/GoogleSignInPlugin/Assets/SignInSample/SigninSampleScript.cs
///
namespace MCP.Authenticate
{
#if ENABLE_GOOGLE_SIGNIN
using Google;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;


    public class GoogleAuthenticator
    {
        private static GoogleSignInConfiguration configuration;
        public static bool _isInitialized = false;
        public static void Initialize(string webClientId)
        {
            try
            {
                if (GoogleSignIn.Configuration == null)
                {
                    configuration = new GoogleSignInConfiguration
                    {
                        WebClientId = webClientId,
                        RequestEmail = true,
                        RequestIdToken = true,
                        RequestAuthCode = true
                    };
                    GoogleSignIn.Configuration = configuration;
                }

                _isInitialized = true;
                //Debug.Log("[GoogleAuthenticator] configuration initialized: " + _isInitialized);
            }
            catch (Exception e)
            {
                //Debug.Log("[GoogleAuthenticator] exception " + e.StackTrace);
        }
    }
    internal static void OnAuthenticationFinished(Task<GoogleSignInUser> user, Action<GoogleSignInUser> onSignInSucceeded = null, Action<string> OnError = null, Action<string> OnCancel = null)
    {
        if (user.IsFaulted)
        {
            using (IEnumerator<Exception> enumerator = user.Exception.InnerExceptions.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    GoogleSignIn.SignInException errorGoogle = (GoogleSignIn.SignInException)enumerator.Current;
                    //Debug.Log("[GoogleAuthenticator] Got Error: " + errorGoogle.Status + " " + errorGoogle.Message);
                }
                else
                {
                    //Debug.Log("[GoogleAuthenticator] Got Unexpected Exception?!?" + user.Exception);
                    //Debug.Log("[GoogleAuthenticator] Got Unexpected Exception?!?" + user.Exception.StackTrace);

                }
            }
            string error = "[GoogleAuthenticator] user is faulted: ";
            //Debug.Log(error);
            OnError(error);
        }
        else if (user.IsCanceled)
        {
            string error = "[GoogleAuthenticator] User Canceled";
            //Debug.Log(error);
            OnCancel(error);
        }
        else
        {
            //Debug.Log("[GoogleAuthenticator] Welcome: " + user.Result.DisplayName + "!" +
               // "\n[GoogleAuthenticator] Email = " + user.Result.Email +
               // "\n[GoogleAuthenticator] Google ID Token = " + user.Result.IdToken);

            if (user != null && IsValidEmail(user.Result.Email))
            {
                onSignInSucceeded(user.Result);
            }
            else
            {
                string error = "InValidEmail";
                OnError(error);
            }
        }
    }
    public static void DoGoogleLogin(string webClientId, Action<GoogleSignInUser> onSignInSucceeded = null, Action<string> OnError = null, Action<string> OnCancel = null)
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        //Debug.Log("[GoogleAuthenticator] check initialized: " + _isInitialized);
        if (!_isInitialized)
        {
            Initialize(webClientId);
            if (!_isInitialized)
            {
                string error = "Can not Initialize";
                OnError(error);
                return;
            }
        }


        try
        {
            //Debug.Log("[GoogleAuthenticator] Web Client Id: " + GoogleSignIn.Configuration.WebClientId);

            GoogleSignIn.DefaultInstance.SignIn().ContinueWith((user) =>
            {
                OnAuthenticationFinished(user, onSignInSucceeded, OnError, OnCancel);

            });
        }
        catch (Exception e)
        {
            //Debug.Log("[GoogleAdaptor] exception " + e.Message);
            //Debug.Log("[GoogleAdaptor] exception " + e.StackTrace);
            string error = "[GoogleAdaptor] exception " + e.Message;
            //ApiUtils.Log("[GoogleAdaptor] exception " + e.StackTrace);
            OnError(error);
        }
    }
    public static void DoGoogleLoginSilently(string webClientId, Action<GoogleSignInUser> onSignInSucceeded = null, Action<string> OnError = null, Action<string> OnCancel = null)
    {
        GoogleSignIn.Configuration = configuration;
        GoogleSignIn.Configuration.UseGameSignIn = false;
        GoogleSignIn.Configuration.RequestIdToken = true;
        //Debug.Log("Calling SignIn Silently");
        if (!_isInitialized)
        {
            Initialize(webClientId);
            if (!_isInitialized)
            {
                string error = "Can not Initialize";
                OnError(error);
                return;
            }
        }
        try
        {
            GoogleSignIn.DefaultInstance.SignInSilently()
              .ContinueWith((user) =>
              {
                  OnAuthenticationFinished(user, onSignInSucceeded, OnError, OnCancel);

              });
        }
        catch (Exception e)
        {
            //Debug.Log("[GoogleAdaptor] exception " + e.Message);
            //Debug.Log("[GoogleAdaptor] exception " + e.StackTrace);
            string error = "[GoogleAdaptor] exception " + e.Message;
            //ApiUtils.Log("[GoogleAdaptor] exception " + e.StackTrace);
            OnError(error);
        }
    }
    public static void DoGoogleLogout()
        {
            GoogleSignIn.DefaultInstance.SignOut();
            _isInitialized = false;
        }
    public static void OnDisconnect()
    {
        //Debug.Log("Calling Disconnect");
        GoogleSignIn.DefaultInstance.Disconnect();
    }

    private static bool IsValidEmail(string inputEmail)
        {
            string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                  @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                  @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
            Regex re = new Regex(strRegex);
            if (re.IsMatch(inputEmail))
                return (true);
            else
                return (false);
        }
    }

#endif
}