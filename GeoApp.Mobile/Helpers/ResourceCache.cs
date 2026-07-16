namespace GeoApp.Mobile.Helpers
{
	public static class ResourceCache
	{
		public static async Task<string> GetCachedFileAsync(
			string resourcePath
		)
		{
			string fileName = Path.GetFileName(resourcePath);
			string destination = Path.Combine(FileSystem.CacheDirectory, fileName);

			if (!File.Exists(destination))
			{
				using Stream source = await FileSystem.OpenAppPackageFileAsync(resourcePath);
				using FileStream target = File.Create(destination);

				await source.CopyToAsync(target);
			}

			return destination;
		}
	}
}