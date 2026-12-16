using CMS.ContactManagement;
using CMS.DataEngine;
using CMS.Globalization;

using Kentico.Xperience.CRM.Common.Mapping;
using Kentico.Xperience.CRM.Common.Services;

using Microsoft.Extensions.DependencyInjection;

namespace Kentico.Xperience.CRM.Common.Configuration;

public abstract class ContactMappingBuilder<TBuilder>
where TBuilder : ContactMappingBuilder<TBuilder>
{
    private readonly IServiceCollection serviceCollection;
    private readonly List<Func<IServiceProvider, ContactFieldToCRMMapping>> fieldMappingFactories = new();

    protected ContactMappingBuilder(IServiceCollection serviceCollection)
    {
        this.serviceCollection = serviceCollection;
    }

    public TBuilder MapField(string contactFieldName, string crmFieldName) =>
        AddFieldMapping(new ContactFieldToCRMMapping(new ContactFieldNameMapping(contactFieldName), new CRMFieldNameMapping(crmFieldName)));

    public TBuilder MapField(Func<ContactInfo, object> mappingFunc, string crmFieldName) =>
        AddFieldMapping(new ContactFieldToCRMMapping(new ContactFieldMappingFunction(mappingFunc), new CRMFieldNameMapping(crmFieldName)));

    /// <summary>
    /// Adds a field mapping
    /// </summary>
    protected TBuilder AddFieldMapping(ContactFieldToCRMMapping fieldMapping) =>
        AddFieldMapping(_ => fieldMapping);

    /// <summary>
    /// Adds a field mapping that is created from the application services when the mapping configuration is built
    /// </summary>
    protected TBuilder AddFieldMapping(Func<IServiceProvider, ContactFieldToCRMMapping> fieldMappingFactory)
    {
        fieldMappingFactories.Add(fieldMappingFactory);
        return (TBuilder)this;
    }

    /// <summary>
    /// Creates the field mappings in the order they were added
    /// </summary>
    protected List<ContactFieldToCRMMapping> BuildFieldMappings(IServiceProvider serviceProvider) =>
        fieldMappingFactories.Select(factory => factory(serviceProvider)).ToList();

    /// <summary>
    /// Maps the display name of the contact's country to a CRM field
    /// </summary>
    protected TBuilder MapCountryField(ICRMFieldMapping crmFieldMapping) =>
        AddFieldMapping(serviceProvider => new ContactFieldToCRMMapping(
            new ContactCountryNameMapping(serviceProvider.GetRequiredService<IInfoProvider<CountryInfo>>()),
            crmFieldMapping));

    /// <summary>
    /// Adds custom service for BizForm item validation before sending to CRM
    /// </summary>
    /// <typeparam name="TService"></typeparam>
    /// <returns></returns>
    public TBuilder AddCustomValidation<TService>()
        where TService : class, IContactsIntegrationValidationService
    {
        serviceCollection.AddSingleton<IContactsIntegrationValidationService, TService>();

        return (TBuilder)this;
    }
}