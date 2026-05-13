﻿﻿﻿using Cms.WebApi.Attributes;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;

namespace Cms.WebApi.Filters
{
    public class UnitOfFilter:IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {

         var result =  await next();// 调用下一个ActionFilter,如果没有，则直接进入用户请求的控制器方法中。
            // 判断最终执行的控制器方法中的代码是否有异常，如果有异常，则直接返回。
            if (result.Exception != null)
            {
                return;
            }
            // 获取ControllerActionDescriptor对象，该对象中包含了用户所请求的控制器方法的描述信息（控制器名字，方法名字，以及方法上面添加的Attribute等信息）
            var controllerActionDesc =  context.ActionDescriptor as ControllerActionDescriptor;
            if (controllerActionDesc == null)
            {
                return;
            }
            // 通过MethodInfo中的GetCustomAttribute方法获取的是添加到用户请求的控制器中某个方法上面的UnitofAttribute
            var unitOfAttribute = controllerActionDesc.MethodInfo.GetCustomAttribute<UnitofAttribute>();
            if (unitOfAttribute == null)
            {
                return;

            }
            // 通过服务定位的方式从，IOC的容器中获取MyDbContext对象
            // TODO: 当DbContext实现后取消注释
            // var myDbContext =  context.HttpContext.RequestServices.GetService(typeof(MyDbContext)) as DbContext;
            // if (myDbContext != null)
            // {
            //   await  myDbContext.SaveChangesAsync();
            // }


        }
    }
}
