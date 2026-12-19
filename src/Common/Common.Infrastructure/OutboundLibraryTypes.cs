using Common.Domain.Outbound;
using Microsoft.AspNetCore.SignalR;

[assembly: OutboundLibraryType(typeof(IGroupManager), OutboundKind.Stores)]
