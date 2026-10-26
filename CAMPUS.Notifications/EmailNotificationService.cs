using CAMPUS.BLL.Notifications;
using CAMPUS.DOMAIN.Entities;
using CAMPUS.DOMAIN.Enums;
using CAMPUS.DOMAIN.Formatting;
using CAMPUS.DOMAIN.Interface;
using CAMPUS.DOMAIN.Repositories;
using Microsoft.Extensions.Logging;

namespace CAMPUS.Notifications;

/// <summary>Sends the CAMPUS e-mails and logs every one of them. It never throws, so an e-mail can never break an action.</summary>
public class EmailNotificationService : INotificationService
{
    private const int MaxErrorLength = 1000;

    private readonly IEmailSender _sender;
    private readonly EmailTemplateBuilder _templates;
    private readonly IUserRepository _users;
    private readonly INotificationLogRepository _logs;
    private readonly TimeProvider _time;
    private readonly ILogger<EmailNotificationService> _logger;

    public EmailNotificationService(
        IEmailSender sender,
        EmailTemplateBuilder templates,
        IUserRepository users,
        INotificationLogRepository logs,
        TimeProvider time,
        ILogger<EmailNotificationService> logger)
    {
        _sender = sender;
        _templates = templates;
        _users = users;
        _logs = logs;
        _time = time;
        _logger = logger;
    }

    public async Task RequestSubmittedAsync(ServiceRequest request)
    {
        try
        {
            var managers = await _users.GetByRoleAsync(Roles.FacilitiesManager);
            if (managers.Count == 0)
            {
                _logger.LogWarning("No facilities managers found, so no e-mail was sent for {RequestCode}.", request.RefCode());
                return;
            }

            foreach (var manager in managers)
            {
                var message = _templates.BuildRequestSubmitted(request, manager);
                await SendAndLogAsync(message, request.Id, NotificationType.RequestSubmitted);
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Sending the submitted e-mails for {RequestCode} failed.", request.RefCode());
        }
    }

    public async Task RequestAssignedAsync(ServiceRequest request)
    {
        try
        {
            if (request.AssignedTeamId is null)
            {
                _logger.LogWarning("{RequestCode} has no team, so no assigned e-mail was sent.", request.RefCode());
                return;
            }

            if (request.Reporter is null || string.IsNullOrWhiteSpace(request.Reporter.Email))
            {
                _logger.LogWarning("{RequestCode} has no reporter e-mail, so the reporter gets no e-mail.", request.RefCode());
            }
            else
            {
                var reporterMessage = _templates.BuildRequestAssigned(request);
                await SendAndLogAsync(reporterMessage, request.Id, NotificationType.RequestAssigned);
            }

            var members = await _users.GetByTeamAsync(request.AssignedTeamId.Value);
            if (members.Count == 0)
            {
                _logger.LogInformation("The team of {RequestCode} has no members, so no team e-mail was sent.", request.RefCode());
                return;
            }

            foreach (var member in members)
            {
                var memberMessage = _templates.BuildTeamAssigned(request, member);
                await SendAndLogAsync(memberMessage, request.Id, NotificationType.TeamAssigned);
            }
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Sending the assigned e-mails for {RequestCode} failed.", request.RefCode());
        }
    }

    // Sends one e-mail and saves one NotificationLog row, whatever happens.
    private async Task SendAndLogAsync(EmailMessage message, int requestId, NotificationType type)
    {
        var succeeded = true;
        string? error = null;

        try
        {
            await _sender.SendAsync(message);
            _logger.LogInformation("{Type} e-mail for {RequestCode} was sent.", type, requestId.ToRefCode());
        }
        catch (Exception exception)
        {
            succeeded = false;
            error = exception.Message.Length > MaxErrorLength ? exception.Message[..MaxErrorLength] : exception.Message;
            _logger.LogWarning(exception, "{Type} e-mail for {RequestCode} could not be sent.", type, requestId.ToRefCode());
        }

        try
        {
            await _logs.AddAsync(new NotificationLog
            {
                ServiceRequestId = requestId,
                Type = type,
                RecipientEmail = message.ToAddress,
                Subject = message.Subject,
                SentAt = _time.GetUtcNow().UtcDateTime,
                Succeeded = succeeded,
                Error = error
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "The log of the {Type} e-mail for {RequestCode} could not be saved.", type, requestId.ToRefCode());
        }
    }
}
