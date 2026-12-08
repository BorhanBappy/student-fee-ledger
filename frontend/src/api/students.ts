import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from './client';
import type { StudentDetails, StudentSummary } from './types';

/** Every student query starts with this key, so one invalidation refreshes the list and the details. */
export const studentsKey = ['students'];
const listKey = (search: string) => [...studentsKey, 'list', search];
export const detailKey = (studentId: string) => [...studentsKey, 'detail', studentId];

export function useStudents(search: string) {
  return useQuery({
    queryKey: listKey(search),
    queryFn: async () =>
      (await api.get<StudentSummary[]>('/students', { params: { search: search || undefined } })).data,
    // Keep the old rows on screen while the next search loads.
    placeholderData: keepPreviousData,
  });
}

export function useStudent(studentId: string) {
  return useQuery({
    queryKey: detailKey(studentId),
    queryFn: async () => (await api.get<StudentDetails>(`/students/${studentId}`)).data,
  });
}

export interface AdmitStudentInput {
  name: string;
  mobile: string;
  branchId: string;
  programId: string;
  courseIds: string[];
  discountPercent: number | null;
}

export function useAdmitStudent() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: async (input: AdmitStudentInput) => (await api.post<StudentDetails>('/students', input)).data,
    onSuccess: (student) => {
      queryClient.setQueryData(detailKey(student.id), student);
      return queryClient.invalidateQueries({ queryKey: [...studentsKey, 'list'] });
    },
  });
}
