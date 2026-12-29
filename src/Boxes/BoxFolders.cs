using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualBasic.FileIO;

namespace DesktopPanel
{
    public class BoxFolders
    {
        readonly string root;

        public BoxFolders(string root)
        {
            this.root = root;
        }

        public List<string> Shortcuts(string box)
        {
            var folder = Path.Combine(root, box);
            if (!Directory.Exists(folder)) return new List<string>();

            return Directory.GetFiles(folder)
                .Where(IsShortcut)
                .OrderBy(path => Path.GetFileName(path), StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }

        public void Create(string box)
        {
            Directory.CreateDirectory(Path.Combine(root, box));
        }

        public void RenameBox(string oldName, string newName)
        {
            var from = Path.Combine(root, oldName);
            if (Directory.Exists(from)) Directory.Move(from, Path.Combine(root, newName));
            else Create(newName);
        }

        public void Add(string box, string source)
        {
            Create(box);
            var folder = Path.Combine(root, box);
            var fromBox = IsShortcut(source) && IsInBox(source);
            if (fromBox && SameFolder(Path.GetDirectoryName(source), folder)) return;

            if (fromBox) MoveIn(source, FreePath(folder, Path.GetFileName(source)));
            else if (IsShortcut(source)) File.Copy(source, FreePath(folder, Path.GetFileName(source)));
            else ShortcutWriter.Write(FreePath(folder, Path.GetFileNameWithoutExtension(source) + ".lnk"), source, "");
        }

        // newest sort counts from the move
        static void MoveIn(string source, string target)
        {
            File.Move(source, target);
            File.SetCreationTimeUtc(target, DateTime.UtcNow);
        }

        public void Rename(string shortcut, string newName)
        {
            var target = Path.Combine(Path.GetDirectoryName(shortcut), newName + Path.GetExtension(shortcut));
            if (!File.Exists(target)) File.Move(shortcut, target);
        }

        public void Remove(string shortcut)
        {
            FileSystem.DeleteFile(shortcut, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
        }

        static bool IsShortcut(string path)
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            return extension == ".lnk" || extension == ".url";
        }

        bool IsInBox(string path)
        {
            var parent = Path.GetDirectoryName(Path.GetDirectoryName(path));
            return parent != null && SameFolder(parent, root);
        }

        static bool SameFolder(string first, string second)
        {
            return string.Equals(Path.GetFullPath(first), Path.GetFullPath(second), StringComparison.OrdinalIgnoreCase);
        }

        static string FreePath(string folder, string fileName)
        {
            var path = Path.Combine(folder, fileName);
            for (var number = 2; File.Exists(path); number++)
            {
                var name = Path.GetFileNameWithoutExtension(fileName) + " (" + number + ")" + Path.GetExtension(fileName);
                path = Path.Combine(folder, name);
            }
            return path;
        }
    }
}
