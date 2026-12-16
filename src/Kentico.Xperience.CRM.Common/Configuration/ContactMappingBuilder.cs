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
    protected readonly List<ContactFieldToCRMMapping> fieldMappings = new();
    private readonly CountryNamePlaceholder countryNamePlaceholder = new();

    protected ContactMappingBuilder(IServiceCollection serviceCollection)
    {
        this.serviceCollection = serviceCollection;
    }

    public TBuilder MapField(string contactFieldName, string crmFieldName)
    {
        fieldMappings.Add(new ContactFieldToCRMMapping(new ContactFieldNameMapping(contactFieldName), new CRMFieldNameMapping(crmFieldName)));
        return (TBuilder)this;
    }

    public TBuilder MapField(Func<ContactInfo, object> mappingFunc, string crmFieldName)
    {
        fieldMappings.Add(new ContactFieldToCRMMapping(new ContactFieldMappingFunction(mappingFunc), new CRMFieldNameMapping(crmFieldName)));
        return (TBuilder)this;
    }

    /// <summary>
    /// Maps the display name of the contact's country to a CRM field
    /// </summary>
    protected TBuilder MapCountryField(ICRMFieldMapping crmFieldMapping)
    {
        fieldMappings.Add(new ContactFieldToCRMMapping(countryNamePlaceholder, crmFieldMapping));
        return (TBuilder)this;
    }

    /// <summary>
    /// Creates the field mappings, with the country mappings resolved from the application services
    /// </summary>
    protected List<ContactFieldToCRMMapping> BuildFieldMappings(IServiceProvider serviceProvider)
    {
        var countryNameMapping = new ContactCountryNameMapping(serviceProvider.GetRequiredService<IInfoProvider<CountryInfo>>());

        return fieldMappings
            .Select(mapping => ReferenceEquals(mapping.ContactFieldMapping, countryNamePlaceholder)
                ? new ContactFieldToCRMMapping(countryNameMapping, mapping.CRMFieldMapping)
                : mapping)
            .ToList();
    }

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

    private sealed class CountryNamePlaceholder : IContactFieldMapping
    {
        public object MapContactField(ContactInfo contactInfo) =>
            throw new InvalidOperationException("The country mapping needs the application services. Register the mapping configuration through the CRM integration service collection extensions.");
    }
}