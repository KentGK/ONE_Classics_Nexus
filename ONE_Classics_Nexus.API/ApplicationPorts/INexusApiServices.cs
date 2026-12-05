using ONE_Classics_Nexus.API.Contracts.Appraisals;

namespace ONE_Classics_Nexus.API.ApplicationPorts;

public interface IAppraisalApiService
{
    Task<AppraisalResponse> CreateAsync(
        CreateAppraisalRequest request,
        CancellationToken cancellationToken);
    Task<AppraisalResponse?> GetByIdAsync(
        Guid appraisalId,
        CancellationToken cancellationToken);
    Task<AppraisalResponse?> UpdateAsync(
        Guid appraisalId,
        UpdateAppraisalRequest request,
        CancellationToken cancellationToken);
    Task<AppraisalListResponse> BrowseAsync(
        BrowseAppraisalsRequest request,
        CancellationToken cancellationToken);
}
