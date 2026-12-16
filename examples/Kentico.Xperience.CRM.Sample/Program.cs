using Kentico.Web.Mvc;
using Kentico.Xperience.CRM.Common.Enums;
using Kentico.Xperience.CRM.Dynamics;
using Kentico.Xperience.CRM.Salesforce;
using Kentico.Xperience.CRM.Sample;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddKentico();

builder.Services.AddAuthentication();

builder.Services.AddControllersWithViews();

builder.Services.AddKenticoCRMDynamics(crm => crm.AddFormWithContactMapping(SampleContactForm.CLASS_NAME));
builder.Services.AddKenticoCRMSalesforce(crm => crm.AddFormWithContactMapping(SampleContactForm.CLASS_NAME));

builder.Services.AddKenticoCRMDynamicsContactsIntegration(crmType: ContactCRMType.Contact);
builder.Services.AddKenticoCRMSalesforceContactsIntegration(crmType: ContactCRMType.Contact);

var app = builder.Build();

app.InitKentico();

app.UseStaticFiles();

app.UseCookiePolicy();

app.UseAuthentication();

app.UseKentico();

app.Kentico().MapRoutes();

app.MapDefaultControllerRoute();

app.Run();