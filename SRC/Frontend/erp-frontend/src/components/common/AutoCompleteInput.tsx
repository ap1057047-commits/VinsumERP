"use client";

import React, { useEffect, useState, useRef } from "react";
import { createPortal } from "react-dom";

export default function AutoCompleteInput({
  value,
  onChange,
  fetchSuggestions,
  placeholder,
  minChars = 3,
  disabled = false,
  error,
  required,
  initialSuggestions,
  prefetch = false,
  onSelect,
}: {
  value: string;
  onChange: (v: string) => void;
  fetchSuggestions: (prefix: string) => Promise<string[]>;
  placeholder?: string;
  minChars?: number;
  disabled?: boolean;
  error?: string | undefined;
  required?: boolean;
  initialSuggestions?: string[];
  prefetch?: boolean;
  onSelect?: (v: string) => void;
}) {
  const [input, setInput] = useState(value ?? "");
  const [suggestions, setSuggestions] = useState<string[]>([]);
  const [suggestionsAll, setSuggestionsAll] = useState<string[] | null>(initialSuggestions ?? null);
  const [open, setOpen] = useState(false);
  const [lastSelected, setLastSelected] = useState<string>("");
  const mounted = useRef(true);
  const inputRef = useRef<HTMLInputElement | null>(null);
  const [portalStyle, setPortalStyle] = useState({ top: 0, left: 0, width: 0 });

  useEffect(() => {
    mounted.current = true;
    return () => {
      mounted.current = false;
    };
  }, []);

  useEffect(() => {
    setInput(value ?? "");
  }, [value]);

  useEffect(() => {
    let cancelled = false;
    const doPrefetch = async () => {
      if (suggestionsAll || !prefetch) return;
      try {
        const vals = await fetchSuggestions("");
        if (cancelled || !mounted.current) return;
        setSuggestionsAll(Array.isArray(vals) ? vals : []);
      } catch {
        // ignore
      }
    };
    doPrefetch();
    return () => { cancelled = true; };
  }, [prefetch, fetchSuggestions, suggestionsAll]);

  useEffect(() => {
    // if parent supplies/updates initialSuggestions asynchronously, reflect it here
    if (initialSuggestions && Array.isArray(initialSuggestions) && initialSuggestions.length > 0) {
      setSuggestionsAll(initialSuggestions);
    } else if (initialSuggestions && Array.isArray(initialSuggestions) && initialSuggestions.length === 0) {
      // if explicitly an empty array, treat as no suggestions yet
      setSuggestionsAll([]);
    }
  }, [initialSuggestions]);

  useEffect(() => {
    let cancelled = false;

    const doLocalFilter = () => {
      if (!suggestionsAll) return false;
      if (!input || input.length < minChars) {
        setSuggestions([]);
        setOpen(false);
        return true;
      }
      if (lastSelected && input === lastSelected) {
        setOpen(false);
        return true;
      }
      const q = input.toLowerCase();
      const filtered = suggestionsAll.filter((s) => s && s.toLowerCase().includes(q));
      setSuggestions(filtered.slice(0, 200));
      setOpen(filtered.length > 0);
      return true;
    };

    const doFetch = async () => {
      if (!input || input.length < minChars) {
        setSuggestions([]);
        setOpen(false);
        return;
      }
      if (lastSelected && input === lastSelected) {
        setOpen(false);
        return;
      }
      try {
        const vals = await fetchSuggestions(input);
        if (cancelled || !mounted.current) return;
        setSuggestions(Array.isArray(vals) ? vals : []);
        setOpen(true);
      } catch {
        if (cancelled || !mounted.current) return;
        setSuggestions([]);
        setOpen(false);
      }
    };

    if (suggestionsAll) {
      doLocalFilter();
      return () => { cancelled = true; };
    }

    const id = setTimeout(doFetch, 250);
    return () => {
      cancelled = true;
      clearTimeout(id);
    };
  }, [input, fetchSuggestions, minChars, suggestionsAll]);

  // position portal when open or when suggestions change
  useEffect(() => {
    if (!open || !inputRef.current) return;
    const update = () => {
      const rect = inputRef.current!.getBoundingClientRect();
      setPortalStyle({ top: rect.bottom + window.scrollY, left: rect.left + window.scrollX, width: rect.width });
    };
    update();
    window.addEventListener("resize", update);
    window.addEventListener("scroll", update, true);
    return () => {
      window.removeEventListener("resize", update);
      window.removeEventListener("scroll", update, true);
    };
  }, [open, suggestions]);

  return (
    <div className={`flex flex-col gap-1.5`}>
      <div className="relative">
        <input
          type="text"
          value={input}
          disabled={disabled}
          ref={inputRef}
          onChange={(e) => {
            setInput(e.target.value);
            onChange(e.target.value);
            setLastSelected("");
          }}
          className={`
            w-full h-10 px-3 rounded-md
            text-sm text-gray-900
            border border-gray-300 bg-white
            transition-all duration-150
            focus:outline-none focus:ring-2 focus:ring-offset-1
            ${
              disabled
                ? "bg-gray-100 border-gray-300 cursor-not-allowed text-gray-500"
                : error
                ? "border-red-500 focus:ring-red-300"
                : "border-gray-300 focus:ring-blue-300 focus:border-blue-500"
            }
          `}
          placeholder={placeholder}
        />

        {open && suggestions.length > 0 && inputRef.current && createPortal(
          <div
            style={{
              position: "absolute",
              top: portalStyle.top,
              left: portalStyle.left,
              width: portalStyle.width,
            }}
          >
            <div className="border border-gray-300 bg-white max-h-40 overflow-auto z-50 shadow-sm">
              {suggestions.map((s) => (
                <div
                  key={s}
                  className="px-2 py-1 hover:bg-gray-100 cursor-pointer"
                  onMouseDown={(e) => {
                    e.preventDefault();
                    onChange(s);
                    setInput(s);
                    setLastSelected(s);
                    setSuggestions([]);
                    setOpen(false);
                    if (typeof onSelect === "function") onSelect(s);
                  }}
                >
                  {s}
                </div>
              ))}
            </div>
          </div>,
          document.body
        )}
      </div>

      <span
        className={`text-xs min-h-[1rem] ${
          error ? "text-red-500" : "text-transparent"
        }`}
      >
        {error || "placeholder"}
      </span>
    </div>
  );
}
