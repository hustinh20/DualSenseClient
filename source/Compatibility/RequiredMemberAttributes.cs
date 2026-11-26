namespace System.Runtime.CompilerServices
{
    /// <summary>
    /// Compiler support type for <c>required</c> members, missing before .NET 7.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false,
        Inherited = false)]
    internal sealed class RequiredMemberAttribute : Attribute
    {
    }

    /// <summary>
    /// Compiler support type for language features that need runtime knowledge, missing before .NET 7.
    /// </summary>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
    internal sealed class CompilerFeatureRequiredAttribute : Attribute
    {
        /// <summary>
        /// Initializes the attribute for the named feature.
        /// </summary>
        /// <param name="featureName">Name of the required compiler feature.</param>
        public CompilerFeatureRequiredAttribute(string featureName)
        {
            FeatureName = featureName;
        }

        /// <summary>
        /// Gets the name of the required compiler feature.
        /// </summary>
        public string FeatureName
        {
            get;
        }

        /// <summary>
        /// Gets or sets whether older compilers may ignore the feature.
        /// </summary>
        public bool IsOptional
        {
            get;
            init;
        }
    }
}

namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// Marks a constructor that sets all required members, missing before .NET 7.
    /// </summary>
    [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
    internal sealed class SetsRequiredMembersAttribute : Attribute
    {
    }
}