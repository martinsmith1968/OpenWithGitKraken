using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio.Shell;

namespace OpenWithGitKraken.Utils
{
    public class GitRepository
    {
        public static string GetFromSelection(DTE2 dte)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            // selection on Project level
            var projectFolder = GetProjectFolder(dte);
            if (!string.IsNullOrEmpty(projectFolder))
            {
                if (ContainsDotGitFolder(projectFolder))
                    return projectFolder;

                if (FindParentGitFolder(projectFolder, out var parentGitFolder))
                    return parentGitFolder;
            }

            // selection on Solution level
            var solutionFolder = GetSolutionFolder(dte);
            if (!string.IsNullOrEmpty(solutionFolder))
            {
                if (ContainsDotGitFolder(solutionFolder))
                    return solutionFolder;

                if (FindParentGitFolder(projectFolder, out var parentGitFolder))
                    return parentGitFolder;
            }

            // no valid .git folder found
            return null;
        }

        private static bool FindParentGitFolder(string startFolder, out string parentGitFolder)
        {
            parentGitFolder = null;

            if (string.IsNullOrEmpty(startFolder))
                return false;

            var startFolderInfo = new DirectoryInfo(startFolder);
            if (startFolderInfo.Name == Path.DirectorySeparatorChar.ToString())
                return false;

            if (FindParentGitFolder(startFolderInfo.Parent?.FullName, out var parentFolder))
            {
                parentGitFolder = parentFolder;
                return true;
            }

            return false;
        }

        private static string GetProjectFolder(DTE2 dte)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            Project project = null;
            try
            {
                var activeProjects = (Array)dte.ActiveSolutionProjects;
                if (activeProjects != null && activeProjects.Length > 0)
                {
                    project = activeProjects.GetValue(0) as Project;
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
            }

            if (project == null || string.IsNullOrEmpty(project.FullName))
            {
                return null;
            }

            string fullPath = null;
            try
            {
                fullPath = project.Properties.Item("FullPath").Value as string;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
            }

            return Directory.Exists(fullPath) ? fullPath : null;
        }

        private static string GetSolutionFolder(DTE2 dte)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            if (dte.Solution != null && !string.IsNullOrEmpty(dte.Solution.FullName))
            {
                return Directory.Exists(dte.Solution.FullName) ? dte.Solution.FullName :
                    Path.GetDirectoryName(dte.Solution.FullName);
            }

            return null;
        }

        private static bool ContainsDotGitFolder(string folderPath)
        {
            return Directory.Exists($"{folderPath}\\.git");
        }
    }
}
