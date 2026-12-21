using MediatR;
using Weavers.Core.Enums;
using Weavers.Core.Extensions;
using Weavers.Core.Handlers.Items;
using Weavers.Core.Handlers.Pipeline;
using Weavers.Core.Models;

namespace Weavers.Core.Handlers.Repos {
  public record AddGithubTokenCommand(int parentId, string name) : IMcpRequest, IRequest<ItemDto>;
  public class AddGithubTokenCommandHandler : IRequestHandler<AddGithubTokenCommand, ItemDto> {
    private IMediator _mediator;
    private FabricDbContext _dbContext;
    public AddGithubTokenCommandHandler(IMediator mediator, FabricDbContext dbContext) {
      _mediator = mediator;
      _dbContext = dbContext;
    }

    public async Task<ItemDto> Handle(AddGithubTokenCommand request, CancellationToken cancellationToken) {
      var item = await _dbContext.GetItemDtoById(request.parentId);
      if (item == null) throw new InvalidOperationException($"Item with ID {request.parentId} not found.");
      if (item == null || item.ItemTypeId != (int)WeItemType.CredentialStoreModel) {
        throw new InvalidOperationException("Invalid parent for adding GitHub token.");
      }
      var newItem = await _mediator.Send(
        new CreateRelatedItemCommand(request.parentId, (int)WeRelationTypes.Contains,
          (int)WeItemType.GitHubCredentialModel, request.name ?? "GitHub Token", "", "{}"));

      if (newItem == null) {
        throw new InvalidOperationException("Failed to create new GitHub token item.");
      }
      return newItem;
    }
  }
}
