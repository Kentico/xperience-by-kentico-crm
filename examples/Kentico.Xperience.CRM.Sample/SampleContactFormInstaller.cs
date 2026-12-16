using CMS;
using CMS.Base;
using CMS.ContactManagement;
using CMS.Core;
using CMS.DataEngine;
using CMS.FormEngine;
using CMS.OnlineForms;
using CMS.Workspaces;

using Kentico.Forms.Web.Mvc;
using Kentico.Xperience.CRM.Sample;

[assembly: RegisterModule(typeof(SampleContactFormInstaller))]

namespace Kentico.Xperience.CRM.Sample;

/// <summary>
/// Creates the sample contact form with a form-to-contact mapping, so an empty database is enough to run the sample.
/// </summary>
internal sealed class SampleContactFormInstaller : Module
{
    private IServiceProvider services = null!;


    public SampleContactFormInstaller() : base(nameof(SampleContactFormInstaller))
    {
    }


    protected override void OnInit(ModuleInitParameters parameters)
    {
        base.OnInit(parameters);

        services = parameters.Services;
        ApplicationEvents.Initialized.Execute += (_, _) => EnsureForm();
    }


    private void EnsureForm()
    {
        var formProvider = services.GetRequiredService<IInfoProvider<BizFormInfo>>();
        if (formProvider.Get().WhereEquals(nameof(BizFormInfo.FormName), SampleContactForm.FORM_NAME).Any())
        {
            return;
        }

        var workspace = services.GetRequiredService<IInfoProvider<WorkspaceInfo>>().Get()
            .OrderBy(nameof(WorkspaceInfo.WorkspaceID))
            .TopN(1)
            .First();

        // Creating the form and saving its fields and mapping commit together, so a failed start does not leave a form without fields.
        using var scope = new CMSTransactionScope();

        var form = services.GetRequiredService<IBizFormManager>().Create(
            new CreateBizFormParameters("CRM sample contact form", workspace.WorkspaceName)
            {
                Name = SampleContactForm.FORM_NAME,
                TableName = SampleContactForm.FORM_NAME,
            });

        var classProvider = services.GetRequiredService<IInfoProvider<DataClassInfo>>();
        var formClass = classProvider.Get(form.FormClassID);
        var definition = new FormInfo(formClass.ClassFormDefinition);

        definition.AddFormItem(CreateField(SampleContactForm.FIRST_NAME, "First name", FieldDataType.Text, TextInputComponent.IDENTIFIER));
        definition.AddFormItem(CreateField(SampleContactForm.LAST_NAME, "Last name", FieldDataType.Text, TextInputComponent.IDENTIFIER));
        definition.AddFormItem(CreateField(SampleContactForm.EMAIL, "Email", FieldDataType.Text, EmailInputComponent.IDENTIFIER));
        definition.AddFormItem(CreateField(SampleContactForm.MESSAGE, "Message", FieldDataType.LongText, TextAreaComponent.IDENTIFIER));

        formClass.ClassFormDefinition = definition.GetXmlDefinition();
        formClass.ClassContactMapping =
            $"""
            <form>
              <field column="{nameof(ContactInfo.ContactFirstName)}" mappedtofield="{SampleContactForm.FIRST_NAME}" />
              <field column="{nameof(ContactInfo.ContactLastName)}" mappedtofield="{SampleContactForm.LAST_NAME}" />
              <field column="{nameof(ContactInfo.ContactEmail)}" mappedtofield="{SampleContactForm.EMAIL}" />
            </form>
            """;
        classProvider.Set(formClass);

        scope.Commit();
    }


    private static FormFieldInfo CreateField(string name, string caption, string dataType, string componentIdentifier)
    {
        var field = new FormFieldInfo
        {
            Name = name,
            DataType = dataType,
            Size = dataType == FieldDataType.Text ? 200 : 0,
            AllowEmpty = true,
            Visible = true,
            Guid = Guid.NewGuid(),
        };

        // The Form Builder renders each field with the form component stored under this key.
        field.Settings["componentidentifier"] = componentIdentifier;
        field.SetPropertyValue(FormFieldPropertyEnum.FieldCaption, caption);

        return field;
    }
}