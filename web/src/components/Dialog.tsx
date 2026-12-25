"use client";

import { X } from "lucide-react";
import { useEffect, useRef } from "react";

/** The browser's own dialog: it keeps the focus inside and closes with Escape. */
export function Dialog({ title, open, onClose, children }: { title: string; open: boolean; onClose: () => void; children: React.ReactNode }) {
  const ref = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    if (open) ref.current?.showModal();
    else ref.current?.close();
  }, [open]);

  return (
    <dialog
      ref={ref}
      aria-label={title}
      onClose={onClose}
      onClick={(e) => e.target === e.currentTarget && onClose()}
      className="m-auto w-[min(34rem,calc(100vw-2rem))] rounded-3xl bg-canvas text-ink"
    >
      {open && (
        <div className="p-6 sm:p-8">
          <div className="mb-6 flex items-center justify-between gap-4">
            <h2 className="text-2xl font-bold tracking-tight">{title}</h2>
            <button type="button" aria-label="Close" onClick={onClose} className="-mr-2 inline-flex h-11 w-11 items-center justify-center rounded-full hover:bg-tint">
              <X aria-hidden="true" className="h-5 w-5" />
            </button>
          </div>
          {children}
        </div>
      )}
    </dialog>
  );
}
