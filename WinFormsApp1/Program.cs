using WinFormsApp1.Models;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // use using keyword to disconnect after ending 'using{------}'
            //using (var context = new DigitalNoteManagerContext())
            //{
            //    var note = new Note
            //    {
            //        Title = "code test",
            //        Content = "Using tools to test project",
            //        CreationDate = DateTime.Now,
            //        UserID = 1
            //    };

            //    context.Notes.Add(note);
            //    context.SaveChanges();
            //    var user = new User { Username = "user1", Password = "123456789" };

            //    if (!context.Users.Any(u => u.Username == "user1"))
            //    {
            //        context.Users.Add(user);
            //        context.SaveChanges();
            //    }

            //    var UpdateUser = context.Users.SingleOrDefault(u => u.UserID == 1);
            //    if (UpdateUser != null)
            //    {
            //        UpdateUser.Username = "Sobhy";
            //        UpdateUser.Password = "Sobhy@123";
            //        context.SaveChanges();
            //    }
            //}
            

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}