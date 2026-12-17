Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData.Models
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Scheduling

Namespace SchedulingDemo
    Public Class Patient
        Public Shared Function Create() As Patient
            Return ViewModelSource.Create(Function() New Patient())
        End Function
        Protected Sub New()
        End Sub

        Public Overridable Property Id As Integer
        Public Overridable Property Name As String
        Public Overridable Property BirthDate As Date
        Public Overridable Property Phone As String
    End Class
    Public Class HospitalDepartment
        Private _Doctors As System.Collections.ObjectModel.ObservableCollection(Of SchedulingDemo.Doctor)
        Public Shared Function Create(id As Integer, name As String) As HospitalDepartment
            Return ViewModelSource.Create(Function() New HospitalDepartment() With {
                .Id = id,
                .Name = name
            })
        End Function
        Protected Sub New()
            Doctors = New ObservableCollection(Of Doctor)()
        End Sub

        Public Overridable Property Id As Integer
        Public Overridable Property Name As String

        Public Property Doctors As ObservableCollection(Of Doctor)
            Get
                Return _Doctors
            End Get
            Private Set(value As ObservableCollection(Of Doctor))
                _Doctors = value
            End Set
        End Property
    End Class
    Public Class Doctor
        Public Shared Function Create() As Doctor
            Return ViewModelSource.Create(Function() New Doctor())
        End Function
        Public Shared Function Create(employee As Employee) As Doctor
            Return ViewModelSource.Create(Function() New Doctor() With {
                .Id = employee.EmployeeID,
                .Name = employee.FullName,
                .Phone = employee.HomePhone,
                .Photo = employee.Photo
            })
        End Function
        Protected Sub New()
        End Sub

        Public Overridable Property Id As Integer
        Public Overridable Property Name As String
        Public Overridable Property Phone As String
        Public Overridable Property Photo As Object
        Public Overridable Property Department As HospitalDepartment
        Public Overridable Property IsVisible As Boolean
    End Class
    Public Class AppointmentLocation
        Public Shared Function Create(id As Integer, caption As String) As AppointmentLocation
            Return ViewModelSource.Create(Function() New AppointmentLocation() With {
                .Id = id,
                .Caption = caption
            })
        End Function
        Protected Sub New()
        End Sub
        Public Overridable Property Id As Integer
        Public Overridable Property Caption As String
    End Class
    Public Class PaymentState
        Public Shared Function Create(id As Integer, caption As String, brushName As String) As PaymentState
            Return ViewModelSource.Create(Function() New PaymentState() With {
                .Id = id,
                .Caption = caption,
                .BrushName = brushName
            })
        End Function
        Protected Sub New()
        End Sub
        Public Overridable Property Id As Integer
        Public Overridable Property Caption As String
        Public Overridable Property BrushName As String
    End Class
    Public Class MedicalAppointment
        Public Shared Function Create() As MedicalAppointment
            Return ViewModelSource.Create(Function() New MedicalAppointment())
        End Function
        Protected Sub New()
        End Sub
        Public Overridable Property Id As Integer
        Public Overridable Property Type As Integer
        Public Overridable Property AllDay As Boolean
        Public Overridable Property StartTime As Date
        Public Overridable Property EndTime As Date
        Public Overridable Property PatientId As Integer?
        Public Overridable Property DoctorId As Integer?
        Public Overridable Property LocationId As Integer
        Public Overridable Property PaymentStateId As Integer
        Public Overridable Property Subject As String
        Public Overridable Property Purpose As String
        Public Overridable Property Note As String
        Public Overridable Property RecurrenceInfo As String
        Public Overridable Property ReminderInfo As String
        Public Overridable Property TimeZoneId As String
    End Class

    Public Module ReceptionDeskData
        Private _PaymentStatePaid As SchedulingDemo.PaymentState, _PaymentStateOverdue As SchedulingDemo.PaymentState, _PaymentStateNotYetBilled As SchedulingDemo.PaymentState
        Public ReadOnly BaseDate As Date = Date.Today
        Public Property Patients As ObservableCollection(Of Patient)
        Public Property Departments As ObservableCollection(Of HospitalDepartment)
        Public Property Doctors As ObservableCollection(Of Doctor)
        Public Property AppointmentLocations As ObservableCollection(Of AppointmentLocation)
        Public Property PaymentStates As ObservableCollection(Of PaymentState)
        Public Property Appointments As ObservableCollection(Of MedicalAppointment)
        Public Property DepartmentPrimaryCare As HospitalDepartment
        Public Property DepartmentOphthalmology As HospitalDepartment
        Public Property DepartmentDermatology As HospitalDepartment
        Public Property DepartmentCardiology As HospitalDepartment
        Private Property AppointmentLocationClinic As AppointmentLocation
        Private Property AppointmentLocationHospital As AppointmentLocation
        Private Property AppointmentLocationHospice As AppointmentLocation
        Private Property AppointmentLocationHouseCall As AppointmentLocation

        Friend Property PaymentStatePaid As PaymentState
            Get
                Return _PaymentStatePaid
            End Get
            Private Set(value As PaymentState)
                _PaymentStatePaid = value
            End Set
        End Property

        Friend Property PaymentStateOverdue As PaymentState
            Get
                Return _PaymentStateOverdue
            End Get
            Private Set(value As PaymentState)
                _PaymentStateOverdue = value
            End Set
        End Property

        Friend Property PaymentStateNotYetBilled As PaymentState
            Get
                Return _PaymentStateNotYetBilled
            End Get
            Private Set(value As PaymentState)
                _PaymentStateNotYetBilled = value
            End Set
        End Property
        Private Property DepartmentPrimaryCare_DurationAndPurposes As Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())
        Private Property DepartmentOphthalmology_DurationAndPurposes As Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())
        Private Property DepartmentDermatology_DurationAndPurposes As Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())
        Private Property DepartmentCardiology_DurationAndPurposes As Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())

        Private ReadOnly random As NonCryptographicRandom
        Sub New()
            random = NonCryptographicRandom.Default
            If ViewModelBase.IsInDesignMode Then
                Patients = New ObservableCollection(Of Patient)()
                Departments = New ObservableCollection(Of HospitalDepartment)()
                Doctors = New ObservableCollection(Of Doctor)()
                AppointmentLocations = New ObservableCollection(Of AppointmentLocation)()
                PaymentStates = New ObservableCollection(Of PaymentState)()
                Appointments = New ObservableCollection(Of MedicalAppointment)()
                Return
            End If
            Call CreatePatients()
            Call CreateDepartments()
            Call CreateDoctors()
            Call CreateAppointmentLocations()
            Call CreatePaymentStates()
            Call CreateDurationAndPurposes()
            Call CreateAppointments()
        End Sub
        Private Sub CreatePatients()
            Dim PatientNames = {"Andrew Glover", "Mark Oliver", "Taylor Riley", "Addison Davis", "Benjamin Hughes", "Lucas Smith", "Robert King", "Laura Callahan", "Miguel Simmons", "Isabella Carter", "Andrew Fuller", "Madeleine Russell", "Steven Buchanan", "Nancy Davolio", "Michael Suyama", "Margaret Peacock", "Janet Leverling", "Ariana Alexander", "Brad Farkus", "Bart Arnaz", "Arnie Schwartz", "Billy Zimmer", "Samantha Piper", "Maggie Boxter", "Terry Bradley", "Greta Sims", "Cindy Stanwick", "Marcus Orbison", "Sandy Bright", "Ken Samuelson", "Brett Wade", "Wally Hobbs", "Brad Jameson", "Karen Goodson", "Morgan Kennedy", "Violet Bailey", "John Heart", "Arthur Miller", "Robert Reagan", "Ed Holmes", "Sammy Hill", "Olivia Peyton", "Jim Packard", "Hannah Brookly", "Harv Mudd", "Todd Hoffman", "Kevin Carter", "Mary Stern", "Robin Cosworth", "Jenny Hobbs", "Dallas Lou"}
            Patients = New ObservableCollection(Of Patient)()
            Dim patientCount = PatientNames.Length
            Dim patientId = 1
            Dim birthday As Date = New Date(1975, 2, 5)
            For i = 0 To patientCount - 1
                Dim patient As Patient = Patient.Create()
                patient.Id = Math.Min(Threading.Interlocked.Increment(patientId), patientId - 1)
                patient.Name = PatientNames(i)
                patient.BirthDate = birthday.AddMonths(random.Next(1, 12)).AddYears(random.Next(0, 20))
                patient.Phone = "(" & random.Next(100, 999).ToString() & ") " & random.Next(100, 999).ToString() & "-" & random.Next(1000, 9999).ToString()
                Patients.Add(patient)
            Next
        End Sub
        Private Sub CreateDepartments()
            Departments = New ObservableCollection(Of HospitalDepartment)()
            DepartmentPrimaryCare = HospitalDepartment.Create(0, "Primary Care")
            DepartmentOphthalmology = HospitalDepartment.Create(1, "Ophthalmology")
            DepartmentDermatology = HospitalDepartment.Create(2, "Dermatology")
            DepartmentCardiology = HospitalDepartment.Create(3, "Cardiology")
            Departments.Add(DepartmentPrimaryCare)
            Departments.Add(DepartmentOphthalmology)
            Departments.Add(DepartmentDermatology)
            Departments.Add(DepartmentCardiology)
        End Sub
        Private Sub CreateDoctors()
            Dim d0 = Doctor.Create(Employees(0))
            Dim d1 = Doctor.Create(Employees(1))
            Dim d2 = Doctor.Create(Employees(2))
            Dim d3 = Doctor.Create(Employees(3))
            Dim d4 = Doctor.Create(Employees(4))
            Dim d5 = Doctor.Create(Employees(5))
            Dim d6 = Doctor.Create(Employees(6))
            Dim d7 = Doctor.Create(Employees(7))
            Doctors = New ObservableCollection(Of Doctor)() From {
                d0,
                d1,
                d2,
                d3,
                d4,
                d5,
                d6,
                d7
            }
            DepartmentPrimaryCare.Doctors.Add(d0)
            DepartmentPrimaryCare.Doctors.Add(d1)
            DepartmentPrimaryCare.Doctors.Add(d2)
            DepartmentOphthalmology.Doctors.Add(d3)
            DepartmentOphthalmology.Doctors.Add(d4)
            DepartmentDermatology.Doctors.Add(d5)
            DepartmentDermatology.Doctors.Add(d6)
            DepartmentCardiology.Doctors.Add(d6)
            d0.Department = DepartmentPrimaryCare
            d1.Department = DepartmentPrimaryCare
            d2.Department = DepartmentPrimaryCare
            d3.Department = DepartmentOphthalmology
            d4.Department = DepartmentOphthalmology
            d5.Department = DepartmentDermatology
            d6.Department = DepartmentDermatology
            d7.Department = DepartmentCardiology
        End Sub
        Private Sub CreateAppointmentLocations()
            AppointmentLocations = New ObservableCollection(Of AppointmentLocation)()
            AppointmentLocationClinic = AppointmentLocation.Create(0, "Clinic")
            AppointmentLocationHospital = AppointmentLocation.Create(1, "Hospital")
            AppointmentLocationHospice = AppointmentLocation.Create(2, "Hospice")
            AppointmentLocationHouseCall = AppointmentLocation.Create(3, "House Call")
            AppointmentLocations.Add(AppointmentLocationClinic)
            AppointmentLocations.Add(AppointmentLocationHospital)
            AppointmentLocations.Add(AppointmentLocationHospice)
            AppointmentLocations.Add(AppointmentLocationHouseCall)
        End Sub
        Private Sub CreatePaymentStates()
            PaymentStates = New ObservableCollection(Of PaymentState)()
            PaymentStatePaid = PaymentState.Create(0, "Paid", DefaultBrushNames.StatusBusy)
            PaymentStateOverdue = PaymentState.Create(1, "Overdue", DefaultBrushNames.StatusOutOfOffice)
            PaymentStateNotYetBilled = PaymentState.Create(2, "Not Yet Billed", DefaultBrushNames.StatusTentative)
            PaymentStates.Add(PaymentStatePaid)
            PaymentStates.Add(PaymentStateOverdue)
            PaymentStates.Add(PaymentStateNotYetBilled)
        End Sub
        Private Sub CreateDurationAndPurposes()
            Dim phoneConsultation = Tuple.Create(TimeSpan.FromMinutes(20), "Phone Consultation")
            Dim caseReview = Tuple.Create(TimeSpan.FromMinutes(20), "Case Review")
            Dim consultation = Tuple.Create(TimeSpan.FromMinutes(40), "Consultation")
            Dim vaccination = Tuple.Create(TimeSpan.FromMinutes(20), "Vaccination")
            Dim reviewOfTestResults = Tuple.Create(TimeSpan.FromMinutes(30), "Review of Test Results")
            Dim annualCheckUp = Tuple.Create(TimeSpan.FromMinutes(30), "Annual Check-Up")
            Dim surgicalReferral = Tuple.Create(TimeSpan.FromMinutes(60), "Surgical Referral")
            Dim eyeExam = Tuple.Create(TimeSpan.FromMinutes(20), "Eye Exam")
            Dim glaucomaSurgery = Tuple.Create(TimeSpan.FromMinutes(60), "Glaucoma Surgery")
            Dim cataractSurgery = Tuple.Create(TimeSpan.FromMinutes(60), "Cataract Surgery")
            Dim biopsy = Tuple.Create(TimeSpan.FromMinutes(40), "Biopsy")
            Dim cancerScreening = Tuple.Create(TimeSpan.FromMinutes(60), "Cancer Screening")
            Dim bypassSurgery = Tuple.Create(TimeSpan.FromMinutes(60), "Bypass Surgery")
            Dim electrocardiogramTest = Tuple.Create(TimeSpan.FromMinutes(30), "Electrocardiogram Test")
            Dim pacemakerImplantation = Tuple.Create(TimeSpan.FromMinutes(60), "Pacemaker Implantation")

            DepartmentPrimaryCare_DurationAndPurposes = New Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())() From {
                {AppointmentLocationClinic,
                {vaccination, reviewOfTestResults, consultation, phoneConsultation, annualCheckUp, surgicalReferral}},
                {AppointmentLocationHospital, New Tuple(Of TimeSpan, String)() {}},
                {AppointmentLocationHospice,
                {vaccination, annualCheckUp, caseReview, consultation}},
                {AppointmentLocationHouseCall,
                {annualCheckUp, caseReview, consultation}}
            }
            DepartmentOphthalmology_DurationAndPurposes = New Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())() From {
                {AppointmentLocationClinic,
                {eyeExam, consultation, phoneConsultation}},
                {AppointmentLocationHospital,
                {glaucomaSurgery, cataractSurgery}},
                {AppointmentLocationHospice,
                {caseReview, consultation}},
                {AppointmentLocationHouseCall,
                {caseReview, consultation}}
            }
            DepartmentDermatology_DurationAndPurposes = New Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())() From {
                {AppointmentLocationClinic,
                {reviewOfTestResults, consultation, phoneConsultation}},
                {AppointmentLocationHospital,
                {biopsy, cancerScreening}},
                {AppointmentLocationHospice,
                {consultation, caseReview}},
                {AppointmentLocationHouseCall,
                {consultation, caseReview}}
            }
            DepartmentCardiology_DurationAndPurposes = New Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)())() From {
                {AppointmentLocationClinic,
                {consultation, phoneConsultation, electrocardiogramTest}},
                {AppointmentLocationHospital,
                {bypassSurgery, pacemakerImplantation}},
                {AppointmentLocationHospice,
                {consultation, caseReview}},
                {AppointmentLocationHouseCall,
                {consultation, caseReview}}
            }
        End Sub
        Private Sub CreateAppointments()
            Appointments = New ObservableCollection(Of MedicalAppointment)()
            Dim appointmentId = 0
            Dim patientIndex = 0
            Dim firstDate = BaseDate.AddDays(-30)
            Dim lastDate = BaseDate.AddDays(30)
            For Each doctor As Doctor In Doctors
                Dim [date] = firstDate
                While [date] < lastDate
                    Dim startTime = [date].AddHours(9)
                    Dim endTime = [date].AddHours(18)
                    Dim time = startTime.AddMinutes(random.Next(0, 8) * 10)
                    While time < endTime
                        Dim patient = Patients(patientIndex)
                        Dim location = GetRandomItem(AppointmentLocations)
                        Dim durationAndPurpose = GetDurationAndPurpose(doctor, location)
                        If durationAndPurpose Is Nothing Then Continue While
                        Dim duration = durationAndPurpose.Item1
                        Dim purpose = durationAndPurpose.Item2
                        Dim paymentState = GetPaymentState(time, duration)

                        If time + duration > endTime Then Exit While

                        Dim apt = MedicalAppointment.Create()
                        apt.Id = appointmentId
                        apt.StartTime = time
                        apt.EndTime = time.Add(duration)
                        apt.PaymentStateId = paymentState.Id
                        apt.Subject = patient.Name
                        apt.PatientId = patient.Id
                        apt.DoctorId = doctor.Id
                        apt.LocationId = location.Id
                        apt.Purpose = purpose
                        Appointments.Add(apt)

                        appointmentId += 1
                        patientIndex += 1
                        If patientIndex >= Patients.Count - 1 Then patientIndex = 0
                        time = time.Add(duration).AddMinutes(random.Next(2, 8) * 10)
                    End While
                    [date] = [date].AddDays(1)
                End While
            Next
        End Sub
        Private Function GetPaymentState(time As Date, duration As TimeSpan) As PaymentState
            If time + duration >= Date.Now Then Return PaymentStateNotYetBilled
            If time.Date = Date.Now.Date Then Return If(GetRandomItem({0, 0, 1}) = 0, PaymentStatePaid, PaymentStateOverdue)
            Return If(GetRandomItem({0, 0, 0, 1}) = 0, PaymentStatePaid, PaymentStateOverdue)
        End Function
        Private Function GetDurationAndPurpose(doctor As Doctor, type As AppointmentLocation) As Tuple(Of TimeSpan, String)
            Dim durationAndPurposes As Dictionary(Of AppointmentLocation, Tuple(Of TimeSpan, String)()) = Nothing
            If doctor.Department Is DepartmentPrimaryCare Then
                durationAndPurposes = DepartmentPrimaryCare_DurationAndPurposes
            ElseIf doctor.Department Is DepartmentOphthalmology Then
                durationAndPurposes = DepartmentOphthalmology_DurationAndPurposes
            ElseIf doctor.Department Is DepartmentDermatology Then
                durationAndPurposes = DepartmentDermatology_DurationAndPurposes
            ElseIf doctor.Department Is DepartmentCardiology Then
                durationAndPurposes = DepartmentCardiology_DurationAndPurposes
            End If
            Return GetRandomItem(durationAndPurposes(type))
        End Function
        Private Function GetRandomItem(Of T)(source As IEnumerable(Of T)) As T
            If source.Count() = 0 Then Return Nothing
            Return source.ElementAt(random.Next(0, source.Count()))
        End Function
    End Module
End Namespace
