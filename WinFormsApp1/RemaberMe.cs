namespace WinFormsApp1;

public class RemaberMe
{

        public void SaveInFile(loginUser Frm)
         {
             File.WriteAllText("RememberMe.txt", Frm.Username+":"+Frm.Password);
         }
    
         public void SaveFileEmptay(loginUser Frm)
         {
             File.WriteAllText("RememberMe.txt", "");
         }
         public void InputFromFile(loginUser Frm)
         {
             string LoginInfo = File.ReadAllText("RememberMe.txt");
             string Username = "";
             string Password = "";
             bool IsUsername = true;

             for (int i = 0; i < LoginInfo.Length; i++)
             {
                 if (LoginInfo[i] == ':')
                 {
                     IsUsername = false;
                 }
                 else
                 {
                     if (IsUsername)
                         Username += LoginInfo[i];
                     else
                         Password += LoginInfo[i];
                 }
             }

             Frm.Username = Username;
             Frm.Password = Password;
         }

}