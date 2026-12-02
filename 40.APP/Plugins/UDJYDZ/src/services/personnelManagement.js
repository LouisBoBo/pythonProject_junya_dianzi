import request from '../utils/request';

export function GetUserWc({condition,}) {
    return request.get(`/UD/MO/UserAttendance/GetUserWc?condition=${condition}`);
}

export function UserChange({condition}) {
    return request.get(`/UD/MO/UserAttendance/UserChange?condition=${condition}`);
}
export function GetQualification({condition}) {
    return request.get(`/UD/MO/UserAttendance/GetQualification?condition=${condition}`);
}
export function AddAttendance(data) {
    let url = '/UD/MO/UserAttendance/AddAttendance';
    return request.post(url, data, {
        mode:'cors',
        headers: {
          //  'Content-Type': 'text/plain'
        },
    });
}