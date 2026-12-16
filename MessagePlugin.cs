using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

using MediaPortal.GUI.Library;
using MediaPortal.InputDevices;

namespace MediaPortal.Plugins
{

  public class MessagePlugin : ISetupForm, IPluginReceiver
  {

    #region Constants

    const int WM_APP = 0x8000;
    const int ID_MESSAGE_COMMAND = 0x18;

    #endregion Constants

    #region Members

    InputHandler inputHandler = new InputHandler("MessagePlugin");

    #endregion Members

    #region IPlugin Members

    public void Start() { }
    public void Stop()  { }

    #endregion

    #region IPluginReceiver Members

    //[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
    public bool WndProc(ref Message msg)
    {
      if (msg.Msg == WM_APP && msg.WParam.ToInt32() == ID_MESSAGE_COMMAND)
      {
        inputHandler.MapAction(msg.LParam.ToInt32() & 0xFFFF);
        return true;
      }

      return false;
    }

    #endregion

    #region ISetupForm Members

    public string Author()        { return "and-81"; }
    public bool CanEnable()       { return true; }
    public bool DefaultEnabled()  { return true; }
    public string Description()   { return "Send windows messages to MediaPortal and map them through the input handler."; }
    public int GetWindowId()      { return 0; }
    public bool HasSetup()        { return true; }
    public string PluginName()    { return "MessagePlugin"; }
    
    public void ShowPlugin()
    {
      InputMappingForm inputMappingForm = new InputMappingForm("MessagePlugin");
      inputMappingForm.ShowDialog();
    }

    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = strButtonImage = strButtonImageFocus = strPictureImage = "";
      return false; 
    }

    #endregion

  }

}
