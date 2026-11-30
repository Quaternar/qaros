// A missing docs page is often one that exists in another docs version: a link to
// /docs/<page>/ (the newest release) for a page only the unreleased working copy has
// so far, or a link to a page a later release moved or dropped. The 404 page uses this
// to send the reader to the same page in the version that has it, so a link written
// today keeps working after the next release.
//
// Pure: takes the docs plugins' global data, no React, no browser APIs.

export type FallbackDoc = { path: string };
export type FallbackVersion = {
  name: string;
  path: string;
  isLast: boolean;
  docs: FallbackDoc[];
};
export type FallbackPlugin = { path: string; versions: FallbackVersion[] };

export type VersionFallback = { path: string; versionName: string };

// Docusaurus serves every page with a trailing slash (`trailingSlash: true`).
function normalize(path: string): string {
  return path.endsWith('/') ? path : `${path}/`;
}

function isUnder(path: string, base: string): boolean {
  return path === base || path.startsWith(normalize(base));
}

// The same page in another version of the docs plugin the path belongs to, or
// undefined. Order tried: the newest release, then the working copy (Dev), then
// older releases, newest first; the version the path itself names is skipped.
export function findVersionFallback(
  pathname: string,
  plugins: FallbackPlugin[],
): VersionFallback | undefined {
  const requested = normalize(pathname);
  for (const plugin of plugins) {
    if (!isUnder(requested, plugin.path)) continue;

    // The version the URL names: the one with the longest matching path, since the
    // newest release sits at the plugin root (/docs) under which /docs/dev nests.
    const named = plugin.versions
      .filter((version) => isUnder(requested, version.path))
      .sort((a, b) => b.path.length - a.path.length)[0];
    if (!named) continue;
    const rest = requested.slice(normalize(named.path).length);

    const latest = plugin.versions.find((version) => version.isLast);
    const current = plugin.versions.find((version) => version.name === 'current');
    const ordered = [latest, current, ...plugin.versions].filter(
      (version, index, all): version is FallbackVersion =>
        version !== undefined && version !== named && all.indexOf(version) === index,
    );
    for (const version of ordered) {
      const target = normalize(normalize(version.path) + rest);
      if (version.docs.some((doc) => normalize(doc.path) === target)) {
        return { path: target, versionName: version.name };
      }
    }
  }
  return undefined;
}
