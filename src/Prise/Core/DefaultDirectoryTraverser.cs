using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Prise
{
    public class DefaultDirectoryTraverser : IDirectoryTraverser
    {
        public IEnumerable<string> TraverseDirectories(string startingPath)
        {
            var directories = new List<string> { startingPath };
            
            try {
                var subDirectories = Directory.GetDirectories(startingPath)
                    .Where(d => !d.EndsWith($"{Path.DirectorySeparatorChar}backups") && 
                                !d.EndsWith($"{Path.DirectorySeparatorChar}updates") &&
                                !d.EndsWith($"{Path.DirectorySeparatorChar}logs"));
                
                directories.AddRange(subDirectories);
            }
            catch (IOException) { } // Dizin erişim hatalarını yut

            return directories;
        }

        public IEnumerable<string> TraverseFiles(string directory, IEnumerable<string> fileTypes)
        {
            return fileTypes
                .SelectMany(p => Directory.GetFiles(directory, p, SearchOption.TopDirectoryOnly))
                // ExcludeRuntimesFolder
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}runtimes{Path.DirectorySeparatorChar}"));
        }

        private IEnumerable<string> ExcludeRuntimesFolder(IEnumerable<string> files) => files.Where(f => !f.Contains($"{Path.DirectorySeparatorChar}runtimes{Path.DirectorySeparatorChar}"));
    }
}