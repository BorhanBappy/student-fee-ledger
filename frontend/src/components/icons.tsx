function Icon({ path }: { path: string }) {
  return (
    <svg width="16" height="16" viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d={path} />
    </svg>
  );
}

export const PlusIcon = () => <Icon path="M8 3v10M3 8h10" />;
export const CloseIcon = () => <Icon path="M4 4l8 8M12 4l-8 8" />;
export const BackIcon = () => <Icon path="M13 8H3M7 4L3 8l4 4" />;
export const PrintIcon = () => <Icon path="M4 6V2h8v4M4 12H2V6h12v6h-2M4 9h8v5H4z" />;
