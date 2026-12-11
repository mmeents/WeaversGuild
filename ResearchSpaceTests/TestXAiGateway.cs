using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Extensions.Logging;
using Weavers.Core.Service;
using Weavers.Core.Models;
using Weavers.Core.Extensions;

namespace ResearchSpaceTests {

  [TestClass]
  public class TestXAiGateway {

    //[TestMethod]
    public async Task TestGetModels() {

      var service = new Weavers.Core.Service.XAiGrokService(new LoggerFactory().CreateLogger<Weavers.Core.Service.XAiGrokService>());
      var models = await service.GetLlmModelsAsync();
      Assert.IsNotNull(models);
      Assert.IsTrue(models.Count > 0);

    }


    [TestMethod]
    public void TestGrokFolder() {

      string grokFolder = WeaverExt.GrokWorkingPath;
      Assert.IsTrue(Directory.Exists(grokFolder), $"Grok folder does not exist: {grokFolder}");

    }


    //[TestMethod]
    public async Task TestChatAsync() {
      // note end users should already be authenticated via another instance of grok open and authorized.
      // end users responsibility to monitor their own usage and ensure they are not exceeding their limits.
      var service = new XAiGrokService(new LoggerFactory().CreateLogger<XAiGrokService>());
      var response = await service.ChatAsync(new ChatRequest { 
        Model = "grok-4.7", 
        Input = "Hello testing the interface to make this call. Are you able to see and run theloommcp help tool? Simple yes or no answer is fine. " 
      });
      Assert.IsNotNull(response);
      Assert.IsTrue(response.Output.Count > 0);

    }

  }
}
