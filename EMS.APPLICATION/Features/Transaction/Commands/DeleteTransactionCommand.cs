using EMS.CORE.Entities;
using EMS.CORE.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EMS.APPLICATION.Features.Transaction.Commands
{
    public record DeleteTransactionCommand(Guid transactionId, string userName) : IRequest<bool>;

    public class DeleteTransactionCommandHandler(ITransactionRepository transactionRepository, UserManager<AppUserEntity> userManager, ILogsRepository logsRepository) : IRequestHandler<DeleteTransactionCommand, bool>
    {
        public async Task<bool> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var appUser = await userManager.FindByNameAsync(request.userName);

            if (appUser is null)
            {
                return false;
            }

            var result = await transactionRepository.DeleteTransactionsAsync(request.transactionId);

            await logsRepository.AddAsync(new LogEntity { UserId = appUser.Id, Username = appUser.UserName, Action = $"Deleted transaction {request.transactionId}" });

            return result;
        }
    }
}