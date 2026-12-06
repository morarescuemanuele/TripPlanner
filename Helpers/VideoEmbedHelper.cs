using Microsoft.AspNetCore.WebUtilities;

namespace TripPlanner.Helpers
{
    public static class VideoEmbedHelper
    {
        private static bool IsValidYouTubeId(string? id)
        {
            if (id is null || id.Length != 11)
            {
                return false;
            }
            foreach (char c in id)
            {
                if (!(char.IsAsciiLetterOrDigit(c) || c == '-' || c == '_'))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsValidVimeoId (string? id)
        {
            if (id is null || id == "")
            {
                return false;
            }
            foreach (char c in id)
            {
                if (!(char.IsAsciiDigit(c)))
                {
                    return false;
                }
            }
            return true;
        }
        

        public static bool TryGetEmbedUrl(string? url, out string? embedUrl)
        {
            embedUrl = null;
            
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri))
            {
                return false;
            }

            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            {
                return false;
            }

            

            string host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www."))
            {
                host = host.Substring("www.".Length);
            }
            if (host.StartsWith("m."))
            {
                host = host.Substring("m.".Length);
            }

            string? id = null;

            switch (host)
            {
                case "youtube.com":
                    if (uri.AbsolutePath.StartsWith("/embed/"))
                    {
                        id = uri.AbsolutePath.Substring("/embed/".Length);
                    }
                    else if (uri.AbsolutePath.StartsWith("/shorts/"))
                    {
                        id = uri.AbsolutePath.Substring("/shorts/".Length);
                    }
                    else if (uri.AbsolutePath.StartsWith("/watch"))
                    {
                        if (QueryHelpers.ParseQuery(uri.Query).TryGetValue("v", out var values))
                        {
                            id = values[0];
                        }
                    }

                    if (IsValidYouTubeId(id))
                    {
                        embedUrl = $"https://www.youtube.com/embed/{id}";
                        return true;
                    }
                    return false;

                case "youtu.be":
                    id = uri.AbsolutePath.Trim('/');
                    if (IsValidYouTubeId(id))
                    {
                        embedUrl = $"https://www.youtube.com/embed/{id}";
                        return true;
                    }
                    return false;

                case "vimeo.com":
                    id = uri.AbsolutePath.Trim('/');
                    if (IsValidVimeoId(id))
                    {
                        embedUrl = $"https://player.vimeo.com/video/{id}";
                        return true;
                    }
                    return false;

                case "player.vimeo.com":
                    if (uri.AbsolutePath.StartsWith("/video/"))
                    {
                        id = uri.AbsolutePath.Substring("/video/".Length);
                    }
                    if (IsValidVimeoId(id))
                    {
                        embedUrl = $"https://player.vimeo.com/video/{id}";
                        return true;
                    }
                    return false;

                default:
                    return false;
            }
        }
    }
}
