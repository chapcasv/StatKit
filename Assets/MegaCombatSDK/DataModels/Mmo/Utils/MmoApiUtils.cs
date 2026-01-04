using MCP.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

namespace MCP.Mmo.Utils
{
    public class MmoApiUtils
    {
        [HideInInspector]
        private static MmoApiUtils _instance;

        public static MmoApiUtils GetInstance()
        {
            if (_instance == null)
                _instance = new MmoApiUtils();

            return _instance;
        }

        public void Initialize()
        {
            PlayerPrefs.SetString(MmoApiSettings.DEVICE_OS, UnityUtils.GetOSFamily());
            PlayerPrefs.SetString(MmoApiSettings.DEVICE_ID, UnityUtils.GetDeviceID());

        }
    }
}
