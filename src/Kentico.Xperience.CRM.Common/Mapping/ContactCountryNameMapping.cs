using CMS.ContactManagement;
using CMS.DataEngine;
using CMS.Globalization;

namespace Kentico.Xperience.CRM.Common.Mapping;

/// <summary>
/// Contact Info mapping to the display name of the contact's country
/// </summary>
public class ContactCountryNameMapping : IContactFieldMapping
{
    private readonly IInfoProvider<CountryInfo> countryInfoProvider;

    public ContactCountryNameMapping(IInfoProvider<CountryInfo> countryInfoProvider)
    {
        this.countryInfoProvider = countryInfoProvider;
    }

    public object MapContactField(ContactInfo contactInfo)
        => contactInfo.ContactCountryID > 0
            ? countryInfoProvider.Get(contactInfo.ContactCountryID)?.CountryDisplayName ?? string.Empty
            : string.Empty;
}