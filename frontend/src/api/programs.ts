import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from './client';
import type { Course, Program } from './types';

const programsKey = ['programs'];

export function usePrograms() {
  return useQuery({
    queryKey: programsKey,
    queryFn: async () => (await api.get<Program[]>('/programs')).data,
  });
}

export interface CreateProgramInput {
  name: string;
}

export function useCreateProgram() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (input: CreateProgramInput) => (await api.post<Program>('/programs', input)).data,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: programsKey }),
  });
}

export interface ChangeCourseFeeInput {
  courseId: string;
  fee: number | null;
}

export function useChangeCourseFee() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ courseId, fee }: ChangeCourseFeeInput) =>
      (await api.patch<Course>(`/courses/${courseId}`, { fee })).data,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: programsKey }),
  });
}

export interface AddCourseInput {
  programId: string;
  name: string;
  fee: number | null;
}

export function useAddCourse() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async ({ programId, ...body }: AddCourseInput) =>
      (await api.post<Course>(`/programs/${programId}/courses`, body)).data,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: programsKey }),
  });
}
