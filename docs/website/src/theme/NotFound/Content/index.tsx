import React, { useEffect, type ReactNode } from 'react';
import Content from '@theme-original/NotFound/Content';
import type ContentType from '@theme/NotFound/Content';
import type { WrapperProps } from '@docusaurus/types';
import { useHistory, useLocation } from '@docusaurus/router';
import { useAllDocsData } from '@docusaurus/plugin-content-docs/client';
import { findVersionFallback } from '@site/src/components/VersionFallback/findVersionFallback';

type Props = WrapperProps<typeof ContentType>;

// Before showing "Page Not Found", look for the same page in another docs version
// (src/components/VersionFallback) and go there instead. A link to /docs/<page>/
// written while <page> exists only in Dev keeps working: today it lands on Dev, and
// once the next release ships the root serves the page itself. The Dev page carries
// the "unreleased" banner, so the reader sees which version they got.
//
// Runs after hydration: GitHub Pages answers every missing URL with the prebuilt
// 404.html, whose server render cannot know the requested path.
export default function ContentWrapper(props: Props): ReactNode {
  const location = useLocation();
  const history = useHistory();
  const allDocsData = useAllDocsData();

  useEffect(() => {
    const fallback = findVersionFallback(location.pathname, Object.values(allDocsData));
    if (fallback) {
      history.replace(`${fallback.path}${location.search}${location.hash}`);
    }
  }, [allDocsData, history, location.hash, location.pathname, location.search]);

  return <Content {...props} />;
}
