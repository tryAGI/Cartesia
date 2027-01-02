
#nullable enable

namespace Cartesia
{
    /// <summary>
    ///
    /// </summary>
    public enum AttachVoiceAccentEnum
    {
        /// <summary>
        ///
        /// </summary>
        Australian,
        /// <summary>
        ///
        /// </summary>
        BrazilianPortuguese,
        /// <summary>
        ///
        /// </summary>
        British,
        /// <summary>
        ///
        /// </summary>
        Bulgarian,
        /// <summary>
        ///
        /// </summary>
        CanadianFrench,
        /// <summary>
        ///
        /// </summary>
        Castilian,
        /// <summary>
        ///
        /// </summary>
        CentralTamil,
        /// <summary>
        ///
        /// </summary>
        CentralThai,
        /// <summary>
        ///
        /// </summary>
        Czech,
        /// <summary>
        ///
        /// </summary>
        Danish,
        /// <summary>
        ///
        /// </summary>
        EuropeanPortuguese,
        /// <summary>
        ///
        /// </summary>
        GeneralAmerican,
        /// <summary>
        ///
        /// </summary>
        IndianEnglish,
        /// <summary>
        ///
        /// </summary>
        IndianUrdu,
        /// <summary>
        ///
        /// </summary>
        Israeli,
        /// <summary>
        ///
        /// </summary>
        Istanbul,
        /// <summary>
        ///
        /// </summary>
        Konkani,
        /// <summary>
        ///
        /// </summary>
        Korean,
        /// <summary>
        ///
        /// </summary>
        Mandarin,
        /// <summary>
        ///
        /// </summary>
        Manila,
        /// <summary>
        ///
        /// </summary>
        Mexican,
        /// <summary>
        ///
        /// </summary>
        ModernStandardArabic,
        /// <summary>
        ///
        /// </summary>
        NorthKerala,
        /// <summary>
        ///
        /// </summary>
        Odia,
        /// <summary>
        ///
        /// </summary>
        Oslo,
        /// <summary>
        ///
        /// </summary>
        Parisian,
        /// <summary>
        ///
        /// </summary>
        Parsi,
        /// <summary>
        ///
        /// </summary>
        Polish,
        /// <summary>
        ///
        /// </summary>
        Powadhi,
        /// <summary>
        ///
        /// </summary>
        Randstad,
        /// <summary>
        ///
        /// </summary>
        Russian,
        /// <summary>
        ///
        /// </summary>
        Slovak,
        /// <summary>
        ///
        /// </summary>
        SouthernKarnataka,
        /// <summary>
        ///
        /// </summary>
        SouthernUs,
        /// <summary>
        ///
        /// </summary>
        StandardGerman,
        /// <summary>
        ///
        /// </summary>
        StandardHindi,
        /// <summary>
        ///
        /// </summary>
        StandardIndonesian,
        /// <summary>
        ///
        /// </summary>
        StandardItalian,
        /// <summary>
        ///
        /// </summary>
        StandardJapanese,
        /// <summary>
        ///
        /// </summary>
        Stockholm,
        /// <summary>
        ///
        /// </summary>
        TaiwaneseMandarin,
        /// <summary>
        ///
        /// </summary>
        Telangana,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AttachVoiceAccentEnumExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AttachVoiceAccentEnum value)
        {
            return value switch
            {
                AttachVoiceAccentEnum.Australian => "australian",
                AttachVoiceAccentEnum.BrazilianPortuguese => "brazilian-portuguese",
                AttachVoiceAccentEnum.British => "british",
                AttachVoiceAccentEnum.Bulgarian => "bulgarian",
                AttachVoiceAccentEnum.CanadianFrench => "canadian-french",
                AttachVoiceAccentEnum.Castilian => "castilian",
                AttachVoiceAccentEnum.CentralTamil => "central-tamil",
                AttachVoiceAccentEnum.CentralThai => "central-thai",
                AttachVoiceAccentEnum.Czech => "czech",
                AttachVoiceAccentEnum.Danish => "danish",
                AttachVoiceAccentEnum.EuropeanPortuguese => "european-portuguese",
                AttachVoiceAccentEnum.GeneralAmerican => "general-american",
                AttachVoiceAccentEnum.IndianEnglish => "indian-english",
                AttachVoiceAccentEnum.IndianUrdu => "indian-urdu",
                AttachVoiceAccentEnum.Israeli => "israeli",
                AttachVoiceAccentEnum.Istanbul => "istanbul",
                AttachVoiceAccentEnum.Konkani => "konkani",
                AttachVoiceAccentEnum.Korean => "korean",
                AttachVoiceAccentEnum.Mandarin => "mandarin",
                AttachVoiceAccentEnum.Manila => "manila",
                AttachVoiceAccentEnum.Mexican => "mexican",
                AttachVoiceAccentEnum.ModernStandardArabic => "modern-standard-arabic",
                AttachVoiceAccentEnum.NorthKerala => "north-kerala",
                AttachVoiceAccentEnum.Odia => "odia",
                AttachVoiceAccentEnum.Oslo => "oslo",
                AttachVoiceAccentEnum.Parisian => "parisian",
                AttachVoiceAccentEnum.Parsi => "parsi",
                AttachVoiceAccentEnum.Polish => "polish",
                AttachVoiceAccentEnum.Powadhi => "powadhi",
                AttachVoiceAccentEnum.Randstad => "randstad",
                AttachVoiceAccentEnum.Russian => "russian",
                AttachVoiceAccentEnum.Slovak => "slovak",
                AttachVoiceAccentEnum.SouthernKarnataka => "southern-karnataka",
                AttachVoiceAccentEnum.SouthernUs => "southern-us",
                AttachVoiceAccentEnum.StandardGerman => "standard-german",
                AttachVoiceAccentEnum.StandardHindi => "standard-hindi",
                AttachVoiceAccentEnum.StandardIndonesian => "standard-indonesian",
                AttachVoiceAccentEnum.StandardItalian => "standard-italian",
                AttachVoiceAccentEnum.StandardJapanese => "standard-japanese",
                AttachVoiceAccentEnum.Stockholm => "stockholm",
                AttachVoiceAccentEnum.TaiwaneseMandarin => "taiwanese-mandarin",
                AttachVoiceAccentEnum.Telangana => "telangana",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AttachVoiceAccentEnum? ToEnum(string value)
        {
            return value switch
            {
                "australian" => AttachVoiceAccentEnum.Australian,
                "brazilian-portuguese" => AttachVoiceAccentEnum.BrazilianPortuguese,
                "british" => AttachVoiceAccentEnum.British,
                "bulgarian" => AttachVoiceAccentEnum.Bulgarian,
                "canadian-french" => AttachVoiceAccentEnum.CanadianFrench,
                "castilian" => AttachVoiceAccentEnum.Castilian,
                "central-tamil" => AttachVoiceAccentEnum.CentralTamil,
                "central-thai" => AttachVoiceAccentEnum.CentralThai,
                "czech" => AttachVoiceAccentEnum.Czech,
                "danish" => AttachVoiceAccentEnum.Danish,
                "european-portuguese" => AttachVoiceAccentEnum.EuropeanPortuguese,
                "general-american" => AttachVoiceAccentEnum.GeneralAmerican,
                "indian-english" => AttachVoiceAccentEnum.IndianEnglish,
                "indian-urdu" => AttachVoiceAccentEnum.IndianUrdu,
                "israeli" => AttachVoiceAccentEnum.Israeli,
                "istanbul" => AttachVoiceAccentEnum.Istanbul,
                "konkani" => AttachVoiceAccentEnum.Konkani,
                "korean" => AttachVoiceAccentEnum.Korean,
                "mandarin" => AttachVoiceAccentEnum.Mandarin,
                "manila" => AttachVoiceAccentEnum.Manila,
                "mexican" => AttachVoiceAccentEnum.Mexican,
                "modern-standard-arabic" => AttachVoiceAccentEnum.ModernStandardArabic,
                "north-kerala" => AttachVoiceAccentEnum.NorthKerala,
                "odia" => AttachVoiceAccentEnum.Odia,
                "oslo" => AttachVoiceAccentEnum.Oslo,
                "parisian" => AttachVoiceAccentEnum.Parisian,
                "parsi" => AttachVoiceAccentEnum.Parsi,
                "polish" => AttachVoiceAccentEnum.Polish,
                "powadhi" => AttachVoiceAccentEnum.Powadhi,
                "randstad" => AttachVoiceAccentEnum.Randstad,
                "russian" => AttachVoiceAccentEnum.Russian,
                "slovak" => AttachVoiceAccentEnum.Slovak,
                "southern-karnataka" => AttachVoiceAccentEnum.SouthernKarnataka,
                "southern-us" => AttachVoiceAccentEnum.SouthernUs,
                "standard-german" => AttachVoiceAccentEnum.StandardGerman,
                "standard-hindi" => AttachVoiceAccentEnum.StandardHindi,
                "standard-indonesian" => AttachVoiceAccentEnum.StandardIndonesian,
                "standard-italian" => AttachVoiceAccentEnum.StandardItalian,
                "standard-japanese" => AttachVoiceAccentEnum.StandardJapanese,
                "stockholm" => AttachVoiceAccentEnum.Stockholm,
                "taiwanese-mandarin" => AttachVoiceAccentEnum.TaiwaneseMandarin,
                "telangana" => AttachVoiceAccentEnum.Telangana,
                _ => null,
            };
        }
    }
}