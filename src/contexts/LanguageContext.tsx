"use client";

import React, { createContext, useContext, useState, useEffect } from 'react';

interface LanguageContextType {
  selectedLanguage: string;
  setSelectedLanguage: (language: string) => void;
  getLanguageCode: (language: string) => string;
  getVoiceForLanguage: (language: string) => string;
}

const LanguageContext = createContext<LanguageContextType | undefined>(undefined);

const languageConfig = {
  'Hindi': { code: 'hi-IN', voice: 'abhilash' },
  'English': { code: 'en-IN', voice: 'anushka' },
  'Bengali': { code: 'bn-IN', voice: 'abhilash' },
  'Tamil': { code: 'ta-IN', voice: 'abhilash' },
  'Telugu': { code: 'te-IN', voice: 'abhilash' },
  'Marathi': { code: 'mr-IN', voice: 'abhilash' },
  'Gujarati': { code: 'gu-IN', voice: 'abhilash' },
  'Kannada': { code: 'kn-IN', voice: 'abhilash' },
  'Malayalam': { code: 'ml-IN', voice: 'abhilash' },
  'Punjabi': { code: 'pa-IN', voice: 'abhilash' },
  'Odia': { code: 'od-IN', voice: 'abhilash' },
  'Assamese': { code: 'as-IN', voice: 'abhilash' }
};

export function LanguageProvider({ children }: { children: React.ReactNode }) {
  const [selectedLanguage, setSelectedLanguage] = useState('Hindi');

  // Load language from localStorage on mount
  useEffect(() => {
    const savedLanguage = localStorage.getItem('adapt-ai-language');
    if (savedLanguage && languageConfig[savedLanguage as keyof typeof languageConfig]) {
      setSelectedLanguage(savedLanguage);
    }
  }, []);

  // Save language to localStorage when changed
  const handleSetLanguage = (language: string) => {
    setSelectedLanguage(language);
    localStorage.setItem('adapt-ai-language', language);
  };

  const getLanguageCode = (language: string) => {
    return languageConfig[language as keyof typeof languageConfig]?.code || 'hi-IN';
  };

  const getVoiceForLanguage = (language: string) => {
    return languageConfig[language as keyof typeof languageConfig]?.voice || 'abhilash';
  };

  return (
    <LanguageContext.Provider
      value={{
        selectedLanguage,
        setSelectedLanguage: handleSetLanguage,
        getLanguageCode,
        getVoiceForLanguage,
      }}
    >
      {children}
    </LanguageContext.Provider>
  );
}

export function useLanguage() {
  const context = useContext(LanguageContext);
  if (context === undefined) {
    throw new Error('useLanguage must be used within a LanguageProvider');
  }
  return context;
}
