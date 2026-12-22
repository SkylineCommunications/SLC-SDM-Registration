namespace Skyline.DataMiner.SDM.Registration.Install
{
	using System;
	using System.Text.RegularExpressions;

	internal struct DataMinerVersion : IEquatable<DataMinerVersion>, IComparable<DataMinerVersion>
	{
		internal static readonly Regex _serverVersionRegex = new Regex(@"^(?<major>\d+)\.(?<minor>\d+)\.(?<feature>\d+)(?:\.(?<patch>\d+))?(?:\s*-\s*(?<build>\d+))?", RegexOptions.Compiled);

		public DataMinerVersion(
			int major,
			int minor,
			int feature,
			int patch = 0,
			int build = 0)
		{
			Major = major;
			Minor = minor;
			Feature = feature;
			Patch = patch;
			Build = build;
		}

		public int Major { get; }

		public int Minor { get; }

		public int Feature { get; }

		public int Patch { get; }

		public int Build { get; }

		public static DataMinerVersion Parse(string versionString)
		{
			if (versionString is null)
			{
				throw new ArgumentNullException(nameof(versionString));
			}

			var match = _serverVersionRegex.Match(versionString);
			if (!match.Success)
			{
				throw new FormatException($"Invalid DataMiner version string: '{versionString}'.");
			}

			var major = Int32.Parse(match.Groups["major"].Value);
			var minor = Int32.Parse(match.Groups["minor"].Value);
			var feature = Int32.Parse(match.Groups["feature"].Value);
			var patch = match.Groups["patch"].Success ? Int32.Parse(match.Groups["patch"].Value) : 0;
			var build = match.Groups["build"].Success ? Int32.Parse(match.Groups["build"].Value) : 0;

			return new DataMinerVersion(major, minor, feature, patch, build);
		}

		public int CompareTo(DataMinerVersion other)
		{
			var comparison = Major.CompareTo(other.Major);
			if (comparison != 0)
			{
				return comparison;
			}

			comparison = Minor.CompareTo(other.Minor);
			if (comparison != 0)
			{
				return comparison;
			}

			comparison = Feature.CompareTo(other.Feature);
			if (comparison != 0)
			{
				return comparison;
			}

			comparison = Patch.CompareTo(other.Patch);
			if (comparison != 0)
			{
				return comparison;
			}

			return Build.CompareTo(other.Build);
		}

		public bool Equals(DataMinerVersion other)
		{
			return Major == other.Major
				&& Minor == other.Minor
				&& Feature == other.Feature
				&& Patch == other.Patch
				&& Build == other.Build;
		}

		public override bool Equals(object obj)
		{
			if (obj is DataMinerVersion)
			{
				return Equals((DataMinerVersion)obj);
			}

			return false;
		}

		public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = Major;
				hashCode = (hashCode * 397) ^ Minor;
				hashCode = (hashCode * 397) ^ Feature;
				hashCode = (hashCode * 397) ^ Patch;
				hashCode = (hashCode * 397) ^ Build;
				return hashCode;
			}
		}

		public static bool operator ==(DataMinerVersion left, DataMinerVersion right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(DataMinerVersion left, DataMinerVersion right)
		{
			return !left.Equals(right);
		}

		public static bool operator <(DataMinerVersion left, DataMinerVersion right)
		{
			return left.CompareTo(right) < 0;
		}

		public static bool operator >(DataMinerVersion left, DataMinerVersion right)
		{
			return left.CompareTo(right) > 0;
		}

		public static bool operator <=(DataMinerVersion left, DataMinerVersion right)
		{
			return left.CompareTo(right) <= 0;
		}

		public static bool operator >=(DataMinerVersion left, DataMinerVersion right)
		{
			return left.CompareTo(right) >= 0;
		}

		public override string ToString()
		{
			return $"{Major}.{Minor}.{Feature}.{Patch}-{Build}";
		}
	}
}
