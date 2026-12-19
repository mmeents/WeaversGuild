using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Weavers.Core.Constants;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;
using Weavers.Core.Service;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading;


namespace Weavers.Core.Handlers.Testing {
  public record AddTestSuiteCommand(int FolderId, string Name, string FilePath, string Option, int TimeoutSec) : IRequest<ItemDto?>;
  public class AddTestSuiteCommandHandler : IRequestHandler<AddTestSuiteCommand, ItemDto?> {
    private readonly IMediator _mediator;
    private readonly FabricDbContext _context;
    private readonly ILogger<AddTestSuiteCommandHandler> _logger;
    public AddTestSuiteCommandHandler(FabricDbContext context, ILogger<AddTestSuiteCommandHandler> logger, IMediator mediator) {
      _context = context;
      _logger = logger;
      _mediator = mediator;
    }
    public async Task<ItemDto?> Handle(AddTestSuiteCommand request, CancellationToken ct) {
      var filePath = request.FilePath;
      if (string.IsNullOrWhiteSpace(request.FilePath)) {
        throw new Exception("File path cannot be null or whitespace");
      }
      if (!File.Exists(filePath)) {
        throw new Exception($"File path {filePath} does not exist");
      }
      HashSet<string> validExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".csproj", ".dll", ".sln" };
      if (!validExts.Contains(Path.GetExtension(filePath))) {
        throw new Exception($"File path {filePath} does not have a valid extension. Valid extensions are: {string.Join(", ", validExts)}");
      }

      var parent = await _context.GetItemDtoById(request.FolderId, ct);      
      if (parent == null) { throw new Exception($"Parent item with id {request.FolderId} not found"); }
      if (!parent.ItemTypeId.IsFolderType()) {
        throw new Exception($"Invalid parent item type {(WeItemType)parent.ItemTypeId} Test Suite needs a folder type as parent");
      }

      var TestSuite = await _mediator.Send(
        new CreateRelatedItemCommand(parent.Id, (int)WeRelationTypes.Contains,
          (int)WeItemType.TestSuiteModel, request.Name, "", "{}"));

      if (TestSuite == null) {
        throw new Exception($"Failed to create Test Suite item under parent {parent.Id}");
      }     
      
      if (!string.IsNullOrWhiteSpace(filePath)) {         
        var filePathProp = TestSuite.Properties.FirstOrDefault(p => p.Name == Cx.ItFilePath);
        if (filePathProp != null) {
          filePathProp.Value = filePath;
          await filePathProp.SaveProp(TestSuite, _mediator);
        }
      }

      if (!string.IsNullOrWhiteSpace(request.Option)) {
        var optionProp = TestSuite.Properties.FirstOrDefault(p => p.Name == Cx.ItOption);
        if (optionProp != null) {
          optionProp.Value = request.Option;
          await optionProp.SaveProp(TestSuite, _mediator);
        }
      }

      var timeoutProp = TestSuite.Properties.FirstOrDefault(p => p.Name == Cx.ItTimeoutSec);
      if (timeoutProp != null) {
        timeoutProp.Value = request.TimeoutSec.ToString();
        await timeoutProp.SaveProp(TestSuite, _mediator);
      }

      return TestSuite;
    }

  }
}
