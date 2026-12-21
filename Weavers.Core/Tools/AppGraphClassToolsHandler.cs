using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Weavers.Core.Constants;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.CSharp;
using Weavers.Core.Models;

namespace Weavers.Core.Tools {
  public interface IAppGraphClassToolsHandler {
    Task<string> AddClassModel(int parentItemId, string? className, bool generateInterface, bool registerDI);
    Task<string> AddClassImportModel(int classItemId, int importClassId);
    Task<string> AddClassPropModel(int classItemId, string propertyName, int? propertyTypeId, int? propertyClassId);
    Task<string> AddClassMethodModel(int classItemId, string methodName, bool? isAsync, int? returnTypeId, int? returnClassId);
    Task<string> AddClassMethodParam(int methodItemId, string paramName, int? paramTypeId, int? paramClassId);
  }


  public class AppGraphClassToolsHandler : IAppGraphClassToolsHandler {
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<AppGraphClassToolsHandler> _logger;

    public AppGraphClassToolsHandler(IServiceScopeFactory serviceScopeFactory, ILogger<AppGraphClassToolsHandler> logger) {
      _serviceScopeFactory = serviceScopeFactory;
      _logger = logger;
    }

    public async Task<string> AddClassModel(int parentItemId, string? className, bool generateInterface, bool registerDI) {
      try {

        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var addedItem = await mediator.Send(new AddClassCommand(parentItemId, className ?? "", generateInterface, registerDI));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddClass, parentItemId);

        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddClass, await context.ToSummary(addedItem, true));
        return opResult.ToString();

      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddClass, parentItemId, $"Failed to add Class {className}");
      }
    }

    public async Task<string> AddClassImportModel(int classItemId, int importClassId) {
      try {

        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();        
        var addedItem = await mediator.Send(new AddClassImportCommand(classItemId, importClassId));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddClassImport, classItemId);        
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddClassImport, await context.ToSummary(addedItem, false));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddClassImport, classItemId, $"Failed to add Class Import id:{importClassId}; msg:{ex.Message}");
      }
    }

    public async Task<string> AddClassPropModel(int classItemId, string propertyName, int? propertyTypeId, int? propertyClassId) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();        
        var addedItem = await mediator.Send(new AddClassPropCommand(classItemId, propertyName, propertyTypeId, propertyClassId));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddClassProperty, classItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddClassProperty, await context.ToSummary(addedItem, false));
        return opResult.ToString();

      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddClassProperty, classItemId, $"Failed to add Class Property id:{classItemId}; msg:{ex.Message}");
      }
    }

    public async Task<string> AddClassMethodModel(int classItemId, string methodName, bool? isAsync, int? returnTypeId, int? returnClassId) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var addedItem = await mediator.Send(new AddClassMethodCommand(classItemId, methodName, isAsync, returnTypeId, returnClassId));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddClassMethod, classItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddClassMethod, await context.ToSummary(addedItem, true));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddClassMethod, classItemId, $"Failed to add Class Method id:{classItemId}; msg:{ex.Message}");
      }
    }

    public async Task<string> AddClassMethodParam(int methodItemId, string paramName, int? paramTypeId, int? paramClassId) {
      try {
        using var scope = _serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<FabricDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var addedItem = await mediator.Send(new AddClassMethodParamCommand(methodItemId, paramName, paramTypeId, paramClassId));
        if (addedItem == null) return _logger.DefaultAddEmptyMessage(Cx.CmdAddClassMethodParam, methodItemId);
        var opResult = McpOpResult.CreateSuccess(Cx.CmdAddClassMethodParam, await context.ToSummary(addedItem, true));
        return opResult.ToString();
      } catch (Exception ex) {
        return ex.ToOpResult(_logger, Cx.CmdAddClassMethodParam, methodItemId, $"Failed to add Class Method Parameter id:{methodItemId}; msg:{ex.Message}");
      }
    }
  }
}



