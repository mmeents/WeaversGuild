using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Extensions;

namespace ResearchSpaceTests {

  //TestClass]
  public class TestICloudFileAttributes {

    //TestMethod]
    public async Task TestCloudFileAttributes() {
      // Set this to a valid path on your system that is managed by iCloud Drive
      var pathToICloudFolder = "C:\\Users\\mattei\\Pictures\\iCloud Photos\\Photos";
      // set this to a placeholder file in that folder to verify it detects it.
      var fileName = "IMG_7452(2).HEIC";

      var testFile = Path.Combine(pathToICloudFolder, fileName);
      var state = CloudFileExts.GetState(testFile);

      if (state == CloudFileState.NotFound) {
        Assert.Fail($"Test file '{testFile}' not found. Please ensure the path is correct and the file exists.");
      } else if (state == CloudFileState.Placeholder || state == CloudFileState.PlaceholderPinned) {

        Console.WriteLine("Before: " + CloudFileExts.Describe(testFile));        // expect Placeholder

        CloudFileExts.Pin(testFile);
        Console.WriteLine("Pinned: " + CloudFileExts.Describe(testFile));        // expect PlaceholderPinned

        var sw = Stopwatch.StartNew();
        var afterState = await CloudFileExts.WaitForLocalAsync(testFile, TimeSpan.FromMinutes(5));
        Console.WriteLine($"After {sw.Elapsed:mm\\:ss}: {CloudFileExts.Describe(testFile)}");   // expect LocalPinned

        if (afterState == CloudFileState.LocalPinned) {
          CloudFileExts.ClearPin(testFile);
          Console.WriteLine("Unpinned: " + CloudFileExts.Describe(testFile));    // expect Local
        }
        Assert.IsTrue(CloudFileExts.IsLocal(testFile), $"Test file '{testFile}' should be local.");

      } else if (state == CloudFileState.Local || state == CloudFileState.LocalPinned) {
        Assert.IsTrue(CloudFileExts.IsLocal(testFile), $"Test file '{testFile}' should be local.");

      }

    }

    //TestMethod]
    public async Task RunReadTestAsync() {
      string path = "C:\\Users\\mattei\\Pictures\\iCloud Photos\\Photos\\IMG_7453(2).HEIC"; // replace with a valid path to a placeholder file
      Console.WriteLine("Before: " + CloudFileExts.Describe(path));        // expect Placeholder
      var sw = Stopwatch.StartNew();
      var bytes = await CloudFileExts.HydrateByReadAsync(path);
      Console.WriteLine($"Read {bytes:N0} bytes in {sw.Elapsed:mm\\:ss}: {CloudFileExts.Describe(path)}");   // expect Local
    }

  }
}
