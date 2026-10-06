using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using ThingsGateway.Admin.Application;

namespace ThingsGateway.Server.IndustrialSecurity;

/// <summary>标记由平台 SDK 验证机器身份和专用 Scope 的通知端点。</summary>
public sealed class ThingGetWayMachineNotificationEndpoint;

/// <summary>平台通知使用机器令牌授权，其他业务请求继续执行原生用户会话和角色校验。</summary>
public sealed class ThingGetWayPlatformAuthorizationHandler(
    ISysUserService users, ISysRoleService roles, ISysDictService dictionaries)
    : BlazorServerAuthenticationHandler(users, roles, dictionaries)
{
    /// <summary>通知端点交给 ASP.NET 身份要求及 SDK Scope 校验，不要求本地用户登录记录。</summary>
    public override Task HandleAsync(AuthorizationHandlerContext context, DefaultHttpContext httpContext)
    {
        if (httpContext?.GetEndpoint()?.Metadata.GetMetadata<ThingGetWayMachineNotificationEndpoint>() is not null)
            return Task.CompletedTask;

        return base.HandleAsync(context, httpContext);
    }
}
