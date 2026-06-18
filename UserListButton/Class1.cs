using Ascon.Pilot.SDK;
using Ascon.Pilot.SDK.Menu;
using System;
using System.ComponentModel.Composition;
using System.Diagnostics;

namespace UserListButton
{
    [Export(typeof(IMenu<MainViewContext>))]
    public class Class1 : IMenu<MainViewContext>
    {
        private const string OPEN_FOLDER = "OpenFolder";

        private readonly string folderPath = @"s:\04_ОИПВ\PILOT\ПОЛЬЗОВАТЕЛИ\";

        [ImportingConstructor]
        public Class1()
        { }

        public void Build(IMenuBuilder builder, MainViewContext context)
        {
            var parentItem = builder.AddItem("UsersMenuGroup", builder.Count).WithHeader("ПОЛЬЗОВАТЕЛИ");

            parentItem.WithSubmenu().AddItem(OPEN_FOLDER, 0).WithHeader("Открыть папку");
        }

        public void OnMenuItemClick(string name, MainViewContext context)
        {
            if (name == OPEN_FOLDER)
            {
                OpenFolderInExplorer(folderPath);
            }
        }

        private void OpenFolderInExplorer(string path)
        {
            Process.Start("explorer.exe", path);
        }
    }
}