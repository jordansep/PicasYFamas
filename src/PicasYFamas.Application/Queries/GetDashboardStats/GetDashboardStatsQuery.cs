using MediatR;

namespace PicasYFamas.Application.Queries.GetDashboardStats;

public record GetDashboardStatsQuery : IRequest<DashboardStatsDto>;
