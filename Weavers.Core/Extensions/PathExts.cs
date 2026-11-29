using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weavers.Core.Extensions {
  public static class PathExts {
    public static PathValidity GetPathValidity(this string? path) {
      if (string.IsNullOrWhiteSpace(path)|| path == "0")
        return PathValidity.Invalid;

      try {
        var fullPath = Path.GetFullPath(path);
        
        if (!Path.IsPathRooted(fullPath))
          return PathValidity.Invalid;

        return (Directory.Exists(fullPath) || File.Exists(fullPath))
            ? PathValidity.ValidAndExists : PathValidity.ValidNotFound;

      } catch (ArgumentException) { 
        return PathValidity.Invalid; 
      } catch (NotSupportedException) { 
        return PathValidity.Invalid; 
      } catch (PathTooLongException) {
        return PathValidity.Invalid; 
      }
    }

    // Convenience wrapper — "can I use this path?" (exists OR could be created)
    public static bool IsValidPath(this string? path) => path.GetPathValidity() != PathValidity.Invalid;

    // "Does this path exist and is the string well-formed?"
    public static bool IsExistingPath(this string? path) =>  path.GetPathValidity() == PathValidity.ValidAndExists;

    public static bool ValidatePath(this string path) {
      var validity = path.GetPathValidity();
      if (validity == PathValidity.Invalid) {
        throw new ArgumentException($"The provided path '{path}' is not valid.");
      }
      if (validity == PathValidity.ValidNotFound) {
        try {
         var info = Directory.CreateDirectory(path);
         validity = path.GetPathValidity(); // re-check validity after creation attempt
        } catch (Exception ex) {
          throw new IOException($"Failed to create directory '{path}'.", ex);
        }
      }
      return validity == PathValidity.ValidAndExists;
    }

    public static string GetFilePathFromFileName(this string fileName) {
      if (string.IsNullOrWhiteSpace(fileName)) {
        throw new ArgumentException("File name cannot be null or whitespace.", nameof(fileName));
      }
      var name = Path.GetFileName(fileName);
      var filePath = fileName.Substring(0, fileName.Length - name.Length);
      return filePath;
    }

    public static string ByDatePath(this string relPath, DateTime? captured) {
      var fileName = Path.GetFileName(relPath);
      if (captured is null) {
        return Path.Combine("_undated", relPath);
      }
      var datePart = Path.Combine(captured.Value.ToString("yyyy"), captured.Value.ToString("MM"), captured.Value.ToString("dd"));
      return Path.Combine(datePart, fileName);
    }

    public static string WithHashSuffix(this string relPath, byte[] hash, int hexChars) {
      var dir = Path.GetDirectoryName(relPath) ?? "";
      var name = Path.GetFileNameWithoutExtension(relPath);
      var ext = Path.GetExtension(relPath);
      var tag = Convert.ToHexString(hash).Substring(0, Math.Min(hexChars, hash.Length * 2)).ToLowerInvariant();
      return Path.Combine(dir, $"{name}_{tag}{ext}");
    }

  }

  public enum PathValidity {
    Invalid,        // string is not a valid path format
    ValidNotFound,  // valid format, does not exist on disk
    ValidAndExists  // valid format, exists on disk
  }


}
