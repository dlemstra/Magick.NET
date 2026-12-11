// Copyright Dirk Lemstra https://github.com/dlemstra/Magick.NET.
// Licensed under the Apache License, Version 2.0.

using System;
using System.IO;
using System.Xml;
using ImageMagick;
using ImageMagick.Configuration;

#if NETCOREAPP
using System.Runtime.CompilerServices;
#endif

namespace Magick.NET.Tests;

public static class TestInitializer
{
    public static MagickFormat DisabledFormat { get; } = new Random().Next(2) == 0 ? MagickFormat.Palm : MagickFormat.Sun;

    public static MagickFormat DisabledModule => DisabledFormat == MagickFormat.Palm ? MagickFormat.Sun : MagickFormat.Palm;

    public static bool IsDisabledModuleFormat(MagickFormat format)
        => format == DisabledModule || (DisabledModule == MagickFormat.Sun && format == MagickFormat.Ras);

#if NETCOREAPP
    [ModuleInitializer]
    public static void InitializeModule()
        => Initialize();
#endif

    public static bool Initialize()
    {
        Ghostscript.Initialize();

        var configFiles = ConfigurationFiles.Default;
        configFiles.Policy.Data = ModifyPolicy(configFiles.Policy.Data);
        configFiles.Type.Data = CreateTypeData();

        var path = Path.Combine(Path.GetTempPath(), "Magick.NET.Tests");
        Cleanup.DeleteDirectory(path);
        Directory.CreateDirectory(path);

        MagickNET.Initialize(configFiles, path);

        // OpenCL should be disabled by default this is a hack to check that.
        if (OpenCL.IsEnabled)
            return false;

        return true;
    }

    /// <summary>
    /// Used by <see cref="MagickNETTests.ThePolicy.ShouldCauseAnExceptionWhenTheCoderIsDisabled"/>.
    /// </summary>
    /// <param name="data">The current policy.</param>
    /// <returns>The new policy.</returns>
    private static string ModifyPolicy(string data)
    {
        var settings = new XmlReaderSettings()
        {
            DtdProcessing = DtdProcessing.Ignore,
        };

        using var stringReader = new StringReader(data);
        using var reader = XmlReader.Create(stringReader, settings);
        var doc = new XmlDocument();
        doc.Load(reader);

        SetPolicyRights(doc, "coder", DisabledFormat.ToString().ToUpperInvariant(), "none");
        SetPolicyRights(doc, "module", "{" + DisabledModule.ToString().ToUpperInvariant() + ",JPEG}", "none");
        SetPolicyRights(doc, "module", "{JPEG}", "read | write");

        return doc.OuterXml;
    }

    private static void SetPolicyRights(XmlDocument doc, string domain, string pattern, string rights)
    {
        var policy = doc.CreateElement("policy");
        SetAttribute(policy, "domain", domain);
        SetAttribute(policy, "rights", rights);
        SetAttribute(policy, "pattern", pattern);

        doc.DocumentElement?.AppendChild(policy);
    }

    private static void SetAttribute(XmlElement element, string name, string value)
    {
        var attribute = element.OwnerDocument.CreateAttribute(name);
        attribute.Value = value;

        element.Attributes.Append(attribute);
    }

    private static string CreateTypeData() => $@"
<?xml version=""1.0""?>
<typemap>
<type format=""ttf"" name=""Arial"" fullname=""Arial"" family=""Arial"" glyphs=""{Files.Fonts.Arial}""/>
<type format=""ttf"" name=""CourierNew"" fullname=""Courier New"" family=""Courier New"" glyphs=""{Files.Fonts.CourierNew}""/>
</typemap>
";
}
