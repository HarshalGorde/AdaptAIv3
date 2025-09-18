"use client";

import React from 'react';
import { useLanguage } from '@/contexts/LanguageContext';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Globe } from 'lucide-react';

const languages = [
  { name: 'Hindi', code: 'hi-IN', flag: '🇮🇳' },
  { name: 'English', code: 'en-IN', flag: '🇮🇳' },
  { name: 'Bengali', code: 'bn-IN', flag: '🇮🇳' },
  { name: 'Tamil', code: 'ta-IN', flag: '🇮🇳' },
  { name: 'Telugu', code: 'te-IN', flag: '🇮🇳' },
  { name: 'Marathi', code: 'mr-IN', flag: '🇮🇳' },
  { name: 'Gujarati', code: 'gu-IN', flag: '🇮🇳' },
  { name: 'Kannada', code: 'kn-IN', flag: '🇮🇳' },
  { name: 'Malayalam', code: 'ml-IN', flag: '🇮🇳' },
  { name: 'Punjabi', code: 'pa-IN', flag: '🇮🇳' },
  { name: 'Odia', code: 'or-IN', flag: '🇮🇳' },
  { name: 'Assamese', code: 'as-IN', flag: '🇮🇳' }
];

export function LanguageSelector() {
  const { selectedLanguage, setSelectedLanguage } = useLanguage();

  return (
    <div className="flex items-center gap-2">
      <Globe className="w-4 h-4 text-muted-foreground" />
      <Select value={selectedLanguage} onValueChange={setSelectedLanguage}>
        <SelectTrigger className="w-[180px]">
          <SelectValue placeholder="Select language" />
        </SelectTrigger>
        <SelectContent>
          {languages.map((language) => (
            <SelectItem key={language.code} value={language.name}>
              <div className="flex items-center gap-2">
                <span>{language.flag}</span>
                <span>{language.name}</span>
              </div>
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
    </div>
  );
}
