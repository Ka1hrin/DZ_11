using System;


namespace Laba13.Houses
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    internal class DeveloperOrganizationAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }

        public DeveloperOrganizationAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }
    }
}
