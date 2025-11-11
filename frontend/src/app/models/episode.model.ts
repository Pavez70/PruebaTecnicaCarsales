export interface Episode {
  id: number;
  name: string;
  airDate: string;
  episodeCode: string;
  characterCount: number;
  url: string;
  created: string;
}

export interface EpisodesResponse {
  episodes: Episode[];
  pagination: {
    currentPage: number;
    totalPages: number;
    totalCount: number;
    hasNext: boolean;
    hasPrevious: boolean;
  };
  appliedFilters: {
    name: string | null;
    episodeCode: string | null;
    hasFilters: boolean;
  };
}

export interface EpisodeByIdResponse extends Episode {}
