import { LocalGet, LocalPost, PaginatedLocalResponse } from "../Models/Local";
import axios from "axios";
import {
  PaginatedReservationResponse,
  ReservationGet,
  ReservationPost,
} from "../Models/Reservation";
import { PaginatedList } from "../Models/PaginatedList";

const api = "https://localhost:7256/api/";

export const PostLocalService = async (localPost: LocalPost) => {
  const response = await axios.post<LocalPost>(api + "Local", localPost);
  return response.data;
};

export const PostReservationService = async (
  reservationPost: ReservationPost,
) => {
  const response = await axios.post<ReservationPost>(
    api + "Reservation",
    reservationPost,
  );
  return response.data;
};

export const GetUserLocalsService = async (
  pageNumber: number,
  pageSize: number,
  searchTerm?: string,
): Promise<PaginatedList<LocalGet>> => {
  const response = await axios.get<PaginatedList<LocalGet>>(api + "Local", {
    params: { pageNumber, pageSize, searchTerm },
  });
  return response.data;
};

export const GetUserReservationsService = async (
  pageNumber: number,
  pageSize: number,
  searchTerm?: string,
  sortOrder?: string | null,
): Promise<PaginatedList<ReservationGet>> => {
  const response = await axios.get<PaginatedList<ReservationGet>>(
    api + "Reservation",
    {
      params: {
        pageNumber,
        pageSize,
        searchTerm,
        sortOrder,
      },
    },
  );
  return response.data;
};

export const UpdateLocalService = async (id: string, localPost: LocalPost) => {
  const response = await axios.put<LocalPost>(`${api}Local/${id}`, localPost);
  return response.data;
};

export const DeleteLocalService = async (id: string) => {
  const response = await axios.delete(`${api}Local/${id}`);
  return response.data;
};

export const DeleteReservationService = async (id: string) => {
  const response = await axios.delete(`${api}Reservation/${id}`);
  return response.data;
};
